using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

public class MariaDbService
{
    //-----------Conexao SQL---------------------------------------------------------------------------------------------
    private readonly string _connectionString;
    public SqlActions Sql { get; }
    public MariaDbService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MariaDbConnection");
        Sql = new SqlActions(this);
    }
    protected MySqlConnection SQLconn()
    {
        var connection = new MySqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
    // Método para testar a conexão com o banco
    public bool TestarConexao()
    {
        try
        {
            using var connection = SQLconn();
            return connection.State == System.Data.ConnectionState.Open;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao conectar: {ex.Message}");
            return false;
        }
    }
    //---------------(END) Conexao SQL--------------------------------------------------------------------------------------------------
    //----------------SQL Actions-----------------------------------------------------------------------------------
    public class SqlActions
    {
        private readonly MariaDbService _db;

        public SqlActions(MariaDbService db)
        {
            _db = db;
        }
        //________________________LOGIN____________________________________________________
        public Conta ValidarLogin(string user, string pass)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = "SELECT * FROM conta WHERE user = @user AND pass = @pass";

                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@user", user);
                command.Parameters.AddWithValue("@pass", pass);

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new Conta
                    {
                        User = reader.GetString("user"),
                        Pass = reader.GetString("pass"),
                        Xpto = reader.GetInt32("xpto")
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao validar Login: {ex.Message}");
                return null;
            }
        }
        public bool ExistUser(string user)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = "SELECT * FROM conta WHERE user = @user";

                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@user", user);

                using var reader = command.ExecuteReader();
                return reader.HasRows;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao verificar usuario: {ex.Message}");
                return false;
            }
        }
        public bool CriarConta(string user, string pass)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                                INSERT INTO conta (user, pass, xpto) VALUES (@user, @pass, 0);
                                INSERT INTO clientes (nome) VALUES ('NotFill');
                            """;

                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@user", user);
                command.Parameters.AddWithValue("@pass", pass);

                int linhasAfetadas = command.ExecuteNonQuery();
                return linhasAfetadas > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao criar conta: {ex.Message}");
                return false;
            }
        }
        //____________________END_LOGIN____________________________________________________

        //____________________USER____________________________________________________
        public List<ContaData> ObterUser(string user, int xpto)
        {
            var lista = new List<ContaData>();

            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            SELECT
                                c.id_cliente,
                                c.nome,
                                c.CEP,
                                c.email,
                                c.phone,
                                d.user,
                                d.xpto
                            FROM clientes c
                            INNER JOIN conta d ON d.id_conta = c.id_cliente
                            """;

                // Se xpto != 1, filtra pelo usuário específico
                if (xpto != 1)
                {
                    sql += " WHERE d.user = @user";
                }

                using var command = new MySqlCommand(sql, connection);

                if (xpto != 1)
                {
                    command.Parameters.AddWithValue("@user", user);
                }

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new ContaData
                    {
                        Id = Convert.ToInt32(reader["id_cliente"]),   // caso queira um valor default
                        Nome = reader["nome"] as string,          // mantém NULL se estiver vazio
                        Email = reader["email"] as string,        // mantém NULL se estiver vazio
                        Phone = reader["phone"] as string,        // mantém NULL se estiver vazio
                        CEP = reader["CEP"] as string,            // mantém NULL se estiver vazio
                        Conta = new List<Conta>
                        {
                            new Conta
                            {
                                User = reader["user"] as string,
                                Xpto = reader["xpto"] as int? ?? 0,
                                Pass = " " // nunca retorna senha
                            }
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar usuário(s): {ex.Message}");
            }

            return lista;
        }
        public bool EditarUser (int id, string nome, string email, string phone, string CEP)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                                UPDATE clientes 
                                SET 
                                    nome = @nome,
                                    email = @email,
                                    phone = @phone,
                                    CEP = @CEP
                                WHERE id_cliente = @id
                            """;
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@phone", phone);
                command.Parameters.AddWithValue("@CEP", CEP);
                command.Parameters.AddWithValue("@id", id);

                int linhasAfetadas = command.ExecuteNonQuery();
                return linhasAfetadas > 0;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Erro ao editar user: {ex.Message}");
                return false;
            }
        }
        public bool Remover_User(int id)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                                DELETE FROM clientes WHERE id_cliente = @id;
                                DELETE FROM conta WHERE id_conta = @id;
                            """;
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);

                int linhasAfetadas = command.ExecuteNonQuery();
                return linhasAfetadas > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao remover usuário: {ex.Message}");
                return false;
            }
        }
        //____________________END_USER____________________________________________________

        //______________________CATEGORIAS_SQL_______________________________________________________        
        public List<Categoria> ObterCategoria()
        {
            var lista = new List<Categoria>();

            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            SELECT * FROM categorias;    
                            """;
                using var command = new MySqlCommand(sql, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Categoria
                    {
                        Id = reader.GetInt32("id_categoria"),
                        Nome = reader.GetString("nome_categoria")
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar dados: {ex.Message}");
            }
            return lista;
        }
        public bool Adicionar_Categoria(string nome)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            INSERT INTO categorias
                                (nome_categoria)
                            VALUES
                                (@nome)
                            """;
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@nome", nome);

                int linhasAfetadas = command.ExecuteNonQuery();
                return linhasAfetadas > 0;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Erro ao adicionar categoria: {ex.Message}");
                return false;
            }
        }
        public bool Editar_Categoria(int id, string nome)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                                UPDATE categorias 
                                SET nome_categoria = @nome 
                                WHERE id_categoria = @id
                            """;
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@id", id);

                int linhasAfetadas = command.ExecuteNonQuery();
                return linhasAfetadas > 0;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Erro ao editar categoria: {ex.Message}");
                return false;
            }
        }
        public bool Remover_Categoria(int id)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                                DELETE FROM categorias
                                WHERE id_categoria = @id;
                                UPDATE produtos 
                                SET id_categoria = 9
                                WHERE id_categoria = @id;
                            """;
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);

                int linhasAfetadas = command.ExecuteNonQuery();
                return linhasAfetadas > 0;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Erro ao remover categoria: {ex.Message}");
                return false;
            }
        }
        //______________________(END)CATEGORIAS_SQL_______________________________________________________                
        
        //______________________GARANTIA_SQL_______________________________________________________                
        public List<Garantia> ObterGarantia()
        {
            var lista = new List<Garantia>();

            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            SELECT * FROM garantias;    
                            """;
                using var command = new MySqlCommand(sql, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Garantia
                    {
                        Id = reader.GetInt32("id"),
                        Nome = reader.GetString("garantia")
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar dados: {ex.Message}");
            }
            return lista;
        }        
        //______________________(END)GARANTIA_SQL_______________________________________________________        
        
        //______________________CAMPANHA_SQL_______________________________________________________                
        public List<Campanha> Obter_Campanha()
        {
            var lista = new List<Campanha>();

            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            SELECT * FROM campanha_ativa;
                            """;

                using var command = new MySqlCommand(sql, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var campanha = new Campanha
                    {
                        Id = reader.GetInt32("id"),
                        Nome = reader.GetString("nome"),
                        Marca = reader.GetString("marca"),
                        Duracao = reader.GetString("duracao"),
                        Desconto = reader.GetInt32("desconto"),
                        Ativo = reader.GetInt32("ativo"),
                        Categoria = reader.GetInt32("categoria")
                    };

                    lista.Add(campanha);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao obter campanhas: " + ex.Message);
            }

            return lista;
        }
        public bool Adicionar_Campanha(string nome, string marca, string duracao, int desconto, int categoria, int ativo)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            INSERT INTO campanha_ativa
                                (nome,
                                marca,
                                duracao,
                                desconto,
                                categoria,
                                ativo)
                            VALUES
                                (@nome,
                                @marca,
                                @duracao,
                                @desconto,
                                @categoria,
                                @ativo)
                            """;
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@duracao", duracao);
                command.Parameters.AddWithValue("@desconto", desconto);
                command.Parameters.AddWithValue("@categoria", categoria);
                command.Parameters.AddWithValue("@ativo", ativo);

                int linhasAfetadas = command.ExecuteNonQuery();
                return linhasAfetadas > 0;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Erro ao adicionar campanha: {ex.Message}");
                return false;
            }
        }
        public bool Ativar_Campanha(int id, int ativo)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            UPDATE campanha_ativa 
                            SET ativo = @ativo 
                            WHERE id = @id;
                            """;
                using var command = new MySqlCommand(sql,connection);
                command.Parameters.AddWithValue("@ativo",ativo);
                command.Parameters.AddWithValue("@id",id);

                int linhasAfetadas = command.ExecuteNonQuery();
                return linhasAfetadas > 0;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Erro ao atualizar campanha: {ex.Message}");
                return false;
            }
        }
        public List<Produtos01> Produtos_Marcas(string? marca)
        {
            var lista = new List<Produtos01>();

            try
            {
                using var connection = _db.SQLconn();

                string sql = """
                    SELECT
                        p.id_produto,
                        p.nome_produto,
                        p.marca,
                        p.valor_produto,
                        g.garantia,
                        cc.ativo,
                        cc.desconto,
                        ct.nome_categoria,
                        s.quantidade
                    FROM produtos p
                    INNER JOIN campanha_ativa cc 
                        ON p.marca = cc.marca
                        AND cc.categoria = p.id_categoria
                    INNER JOIN categorias ct 
                        ON ct.id_categoria = p.id_categoria
                    INNER JOIN stock_campanha s 
                        ON s.id_SC = p.id_produto
                    INNER JOIN garantias g 
                        ON g.id = p.id_garantia
                """;
                if (!string.IsNullOrWhiteSpace(marca))
                {
                    sql += "\nWHERE p.marca = @marca;";
                }
                else
                {
                    sql += "\nWHERE cc.ativo = 1;";
                }

                using var command = new MySqlCommand(sql, connection);
                if (!string.IsNullOrWhiteSpace(marca))
                {
                    command.Parameters.AddWithValue("@marca", marca);
                }

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Produtos01
                    {
                        Id = reader.GetInt32("id_produto"),
                        Nome = reader.GetString("nome_produto"),
                        Valor = reader.GetDouble("valor_produto"),
                        Quantidade = reader.GetInt32("quantidade"),
                        Garantia = reader.GetString("garantia"),
                        Marca = reader.GetString("marca"),
                        Categoria = reader.GetString("nome_categoria"),
                        Ativo = reader.GetInt32("ativo"),
                        Desconto = reader.GetInt32("desconto")
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar dados: {ex.Message}");
            }

            return lista;
        }
        //______________________(END)CAMPANHA_SQL_______________________________________________________                
        
        //______________________PRODUTOS_SQL_______________________________________________________        
        public bool Realizar_Compra(int id, int quantidade, string user)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            UPDATE stock_campanha
                            SET quantidade = @quantidade
                            WHERE id_SC = @id;
                            INSERT INTO compra_cliente (id_produto, user)
                            VALUES (@id, @user);
                            """;
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@user", user);
                command.Parameters.AddWithValue("@quantidade", quantidade);

                int linhas = command.ExecuteNonQuery();
                return linhas > 0;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Erro realizar compra: {ex.Message}");
                return false;
            }
        }
        public Produtos01 VisualizarProduto(int id)
        {
            Produtos01 produtos = null;
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            SELECT
                                p.id_produto,
                                p.nome_produto,
                                p.marca,
                                p.valor_produto,
                                c.nome_categoria,
                                g.garantia,
                                s.quantidade,
                                COALESCE(a.ativo, 0) as ativo,
                                COALESCE(a.desconto, 0) as desconto
                            FROM
                                produtos p
                            INNER JOIN
                                categorias c 
                                ON p.id_categoria = c.id_categoria
                            INNER JOIN
                                garantias g 
                                ON p.id_garantia = g.id
                            INNER JOIN
                                stock_campanha s 
                                ON p.id_produto = s.id_SC
                            LEFT JOIN 
                                campanha_ativa a 
                                ON a.marca = p.marca
                                AND a.categoria = p.id_categoria
                                AND a.ativo = 1
                            WHERE p.id_produto = @id
                            """;
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id",id);   

                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    produtos = new Produtos01
                    {
                        Id = reader.GetInt32("id_produto"),
                        Nome = reader.GetString("nome_produto"),
                        Valor = reader.GetDouble("valor_produto"),
                        Quantidade = reader.GetInt32("quantidade"),
                        Garantia = reader.GetString("garantia"),
                        Marca = reader.GetString("marca"),
                        Categoria = reader.GetString("nome_categoria"),
                        Ativo = reader.GetInt32("ativo"),
                        Desconto = reader.GetInt32("desconto")
                    };
                }  
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar produto: {ex.Message}");
            }
            return produtos;
        }
        public List<Produtos01> ObterProdutos(int? id = null)
        {
            var lista = new List<Produtos01>();

            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            SELECT
                                p.id_produto,
                                p.nome_produto,
                                p.marca,
                                p.valor_produto,
                                c.nome_categoria,
                                g.garantia,
                                s.quantidade
                            FROM
                                produtos p
                            INNER JOIN
                                categorias c on p.id_categoria = c.id_categoria
                            INNER JOIN
                                garantias g on p.id_garantia = g.id
                            INNER JOIN
                                stock_campanha s on p.id_produto = s.id_SC
                            """;

                if (id.HasValue)
                {
                    sql += "\nWHERE p.id_produto = @id";
                }
                using var command = new MySqlCommand(sql, connection);

                if (id.HasValue)
                {
                    command.Parameters.AddWithValue("@id", id.Value);
                }
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Produtos01
                    {
                        Id = reader.GetInt32("id_produto"),
                        Quantidade = reader.GetInt32("quantidade"),
                        Nome = reader.GetString("nome_produto"),
                        Valor = reader.GetDouble("valor_produto"),
                        Garantia = reader.GetString("garantia"),
                        Marca = reader.GetString("marca"),
                        Categoria = reader.GetString("nome_categoria")
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar dados: {ex.Message}");
            }

            return lista;
        }
        public bool Adicionar_Produto(string nome, string marca, double valor, int quantidade, int garantia, int categoria)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                            INSERT INTO produtos 
                                (nome_produto,
                                marca,
                                valor_produto,
                                id_garantia,
                                id_categoria)
                            VALUES 
                                (@nome,
                                @marca,
                                @valor,
                                @garantia,
                                @categoria);
                            INSERT INTO stock_campanha 
                                (quantidade,
                                id_categoria)
                            VALUES
                                (@quantidade,
                                @categoria);
                            """;
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@valor", valor);
                command.Parameters.AddWithValue("@garantia", garantia);
                command.Parameters.AddWithValue("@categoria", categoria);
                command.Parameters.AddWithValue("@quantidade", quantidade);

                int linhasAfetadas = command.ExecuteNonQuery();
                return linhasAfetadas > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao adicionar produto: {ex.Message}");
                return false;
            }
        }
        public bool Editar_Produto(int id, string nome, string marca, double valor, int quantidade, int garantia, int categoria)
        {
            //gaurda o id de garantia e categoria como 0, pq???
            try
            {
                using var connection = _db.SQLconn();

                string sql = """
                    UPDATE produtos AS p
                    INNER JOIN stock_campanha AS s ON s.id_SC = p.id_produto
                    SET 
                        p.nome_produto = @nome,
                        p.marca = @marca,
                        p.valor_produto = @valor,
                        p.id_categoria = @categoria,
                        p.id_garantia = @garantia,
                        s.quantidade = @quantidade
                    WHERE p.id_produto = @id;
                """;


                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@nome", nome);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@valor", valor);
                command.Parameters.AddWithValue("@quantidade", quantidade);
                command.Parameters.AddWithValue("@garantia", garantia);
                command.Parameters.AddWithValue("@categoria", categoria);


                int linhasAfetadas = command.ExecuteNonQuery();
                return linhasAfetadas > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao editar produto: {ex.Message}");
                return false;
            }
        }
        public bool Remover_Produto(int id)
        {
            try
            {
                using var connection = _db.SQLconn();
                string sql = """
                                DELETE FROM produtos
                                WHERE 
                                id_produto = @id;
                                DELETE FROM stock_campanha
                                WHERE
                                id_SC = @id;
                            """;
                using var command = new MySqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao executar comando" + ex.Message);
                return false;
            }
        }
        //______________________END_PRODUTOS_SQL_______________________________________________________    
    }
    //------------------------(END)SQL Actions---------------------------------------------------------------------------------------------
}

