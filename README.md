# CP02

1. Conceitos fundamentais 
Explique, com suas próprias palavras, os quatro princípios básicos da Orientação a Objetos: encapsulamento, herança, polimorfismo e abstração. Para cada princípio, cite um exemplo simples em C# que ilustre seu uso. (Referência aos princípios.)

  Herança -> possibilita que uma classe herde coisas de outra. 
  EX: class Carro extends Veiculo herda atributos e métodos de Veiculo

  Encapsulamento -> protege os dados, permindo o acesso apenas por métodos controlados 
  EX: usar o private

  Polimorfismo -> Ele permite que métodos com o memso nome se comporte diferente dependendo do contexto
  EX: sobrescrever @overide em algum método em classes diferentes 

  Abstração -> Aqui podemos modelar objetos da vida real trazendo só os detalhes relevantes
  EX: uma classe Carro tem atributos como cor e velocidade, mas não precisa detalhar como o motor funciona internamente
___________________________________________________________________________________________________________________________________________________________________________________________

2. Classe vs. objeto
Descreva a diferença entre classe e objeto em C#. Em seguida, escreva um pequeno trecho de código que declara uma classe simples e cria uma instância (objeto) dessa classe.

  classe - > é o modelo que define a estrutura e o comportamento de um tipo de objeto, como se fosse uma receita de bolo 
  objeto -> um objeto é uma entidade indiviadual e concreta, uma coisa criada a partir da classe

  class Pessoa:
    def __init__(self, nome, idade):
        self.nome = nome
        self.idade = idade
    def apresentar(self):
        print(f"Olá, meu nome é {self.nome} e tenho {self.idade} anos.")

  # Criação de uma instância da classe
  pessoa1 = Pessoa("Maria", 30)

  # Chamando um método da instância
  pessoa1.apresentar()

___________________________________________________________________________________________________________________________________________________________________________________________

3. Modificadores de acesso A apresentacao de slide menciona diferentes modificadores de acesso em C#: public, private e protected. Explique o significado de cada um e discuta em que situações eles devem ser utilizados ao projetar classes

   public -> Vamos usar o public para tudo q precisarmos acessar em qualquer lugar do cod.
   EX: um método calcular de uma calculadora

   private -> Vamos usar para detalhes internos de implementação que não devem ser acessados ou expostos a outras classes
   EX: uma propriedade saldo de uma contaBancaria

   protect -> Vamos usar para que devem ser acessiveis dentro da classe que os define e em qualque classe que herde dela
   EX: de uma classe base animal, um metodo dormir pode ser protect

___________________________________________________________________________________________________________________________________________________________________________________________

4. Sobrecarga e sobrescrita 
Defina sobrecarga (overloading) e sobrescrita (overriding) de métodos em C#. Explique as diferenças entre esses dois mecanismos de polimorfismo e forneça um exemplo de código para cada caso.

  sobrecarga -> A sobrecarga de métodos ocorre quando uma classe tem vários métodos com o mesmo nome, mas com assinaturas diferentes, ou seja, o número de parâmetros ou os tipos de     
  parâmetros são diferentes.
  EX:
      using System;
        public class Calculadora
        {
            // Sobrecarga do método Somar com 2 parâmetros
            public int Somar(int a, int b)
            {
                return a + b;
            }
            // Sobrecarga do método Somar com 3 parâmetros
            public int Somar(int a, int b, int c)
            {
                return a + b + c;
            }
            // Sobrecarga do método Somar com 2 parâmetros de tipo diferente
            public double Somar(double a, double b)
            {
                return a + b;
            }
        }
        class Program
        {
            static void Main()
            {
                var calc = new Calculadora();
                Console.WriteLine("Soma de 2 inteiros: " + calc.Somar(10, 20));        // Chama o método com 2 parâmetros inteiros
                Console.WriteLine("Soma de 3 inteiros: " + calc.Somar(10, 20, 30));    // Chama o método com 3 parâmetros inteiros
                Console.WriteLine("Soma de 2 doubles: " + calc.Somar(10.5, 20.3));    // Chama o método com 2 parâmetros double
            }
        }


  sobrescrita -> A sobrescrita de métodos ocorre quando uma classe derivada redefine um método da classe base. O método sobrescrito mantém o mesmo nome, a mesma assinatura e o mesmo   
  tipo de retorno
EX: 
    using System;
        public class Animal
        {
            // Método virtual na classe base
            public virtual void FazerSom()
            {
                Console.WriteLine("O animal faz um som.");
            }
        }
        public class Cachorro : Animal
        {
            // Sobrescreve o método da classe base
            public override void FazerSom()
            {
                Console.WriteLine("O cachorro late.");
            }
        }
        public class Gato : Animal
        {
            // Sobrescreve o método da classe base
            public override void FazerSom()
            {
                Console.WriteLine("O gato mia.");
            }
        }
        class Program
        {
            static void Main()
            {
                Animal meuCachorro = new Cachorro();
                Animal meuGato = new Gato();
                meuCachorro.FazerSom();  // Saída: O cachorro late.
                meuGato.FazerSom();      // Saída: O gato mia.
            }
        }






  
  
