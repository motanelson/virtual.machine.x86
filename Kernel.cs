using System;
using System.Collections.Generic;
using System.Text;
using Sys = Cosmos.System;
using System.IO;
using Cosmos.HAL.BlockDevice.Registers;
using System.Diagnostics.Metrics;



namespace simul
{
    public class Kernel : Sys.Kernel
    

        

    {
        Sys.FileSystem.CosmosVFS fs;

        // Virtual registers
        int AX;
        int BX;
        int CX;

        // Virtual memory containing X# instructions
        string[] memory;

        // Virtual stack
        int[] stack;
        int stackPointer;

        // Virtual instruction pointer
        int IP;

        bool running;

        protected override void BeforeRun()
        {
            fs = new Sys.FileSystem.CosmosVFS();
            Sys.FileSystem.VFS.VFSManager.RegisterVFS(fs);

            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            
        }

        protected override void Run()
        {
            Console.Write("File name: ");
            string filename = "0:\\" + Console.ReadLine();

            if (filename == null || filename.Length == 0)
                filename = "my.asm";

            string[] lines = new string[3000];

            // Load existing file or create an empty document
            string[] lines2 = new string[0];
            if (File.Exists(filename))
            {
                string content = File.ReadAllText(filename);
                content = content.Replace("\r", "");
                string[] parts = content.Split('\n');
                 lines2 = new string[parts.Length];
                string s = "";
                int Counters = 0;
                foreach (string line in parts)
                {
                    s = line.Trim();
                    if (s != "") lines2[Counters] = s;

                    Counters++;
                }
            }

            InitializeMachine(lines2);
            Execute();

            Console.WriteLine();
            Console.WriteLine("Returned to main loop.");
        }

        void InitializeMachine(string[] s)
        {
            // X# virtual program
            memory = s;

            // Initialize virtual stack
            stack = new int[32];
            stackPointer = 0;

            // Reset virtual registers
            AX = 0;
            BX = 0;
            CX = 0;

            // Reset instruction pointer
            IP = 0;

            running = true;
        }

        void Execute()
        {
            Console.WriteLine();
            Console.WriteLine("[VM] Entering X# simulation.");

            while (running)
            {
                if (IP < 0 || IP >= memory.Length)
                {
                    running = false;
                    break;
                }

                string line = memory[IP];

                // Ignore labels
                if (line.StartsWith("@"))
                {
                    IP++;
                    continue;
                }

                string[] t = Tokenize(line);

                if (t[0] == "MOV")
                {
                    ExecuteMOV(t);
                    IP++;
                }
                else if (t[0] == "CALL")
                {
                    ExecuteCALL(t);
                }
                else if (t[0] == "RET")
                {
                    ExecuteRET();
                }
                else if (t[0] == "JMP")
                {
                    ExecuteJMP(t);
                }
                else if (t[0] == "HLT")
                {
                    Console.WriteLine("[VM] HLT instruction.");
                    running = false;
                }
                else
                {
                    Console.WriteLine("[VM] Unknown instruction: " + line);
                    IP++;
                }
            }

            Console.WriteLine("[VM] Exiting X# simulation.");
            PrintRegisters();
        }

        void ExecuteMOV(string[] t)
        {
            if (t[1] == "AX")
            {
                AX = GetValue(t[2]);
            }
            else if (t[1] == "BX")
            {
                BX = GetValue(t[2]);
            }
            else if (t[1] == "CX")
            {
                CX = GetValue(t[2]);
            }

            Console.WriteLine("[MOV] " + t[1] + " = " + t[2]);
        }

        int GetValue(string value)
        {
            if (value == "AX") return AX;
            if (value == "BX") return BX;
            if (value == "CX") return CX;

            int result = 0;
            int.TryParse(value, out result);
            return result;
        }

        void ExecuteCALL(string[] t)
        {
            // Save return address
            if (stackPointer >= stack.Length)
            {
                Console.WriteLine("[VM] Stack overflow!");
                running = false;
                return;
            }

            stack[stackPointer] = IP + 1;
            stackPointer++;

            Console.WriteLine("[CALL] " + t[1]);

            // Find target label
            IP = FindLabel(t[1]);
        }

        void ExecuteRET()
        {
            Console.WriteLine("[RET] Returning from X# routine.");

            if (stackPointer <= 0)
            {
                Console.WriteLine("[VM] Stack empty!");
                running = false;
                return;
            }

            stackPointer--;

            // Restore return address
            IP = stack[stackPointer];

            Console.WriteLine("[VM] Returned from routine.");
        }

        void ExecuteJMP(string[] t)
        {
            Console.WriteLine("[JMP] " + t[1]);
            IP = FindLabel(t[1]);
        }

        int FindLabel(string label)
        {
            for (int i = 0; i < memory.Length; i++)
            {
                if (memory[i] == "@" + label)
                {
                    return i + 1;
                }
            }

            Console.WriteLine("[VM] Label not found: " + label);
            running = false;

            return 0;
        }

        string[] Tokenize(string line)
        {
            string[] tokens = new string[3];

            int tokenIndex = 0;
            int start = 0;

            for (int i = 0; i <= line.Length; i++)
            {
                if (i == line.Length || line[i] == ' ')
                {
                    if (i > start && tokenIndex < 3)
                    {
                        tokens[tokenIndex] = line.Substring(start, i - start);
                        tokenIndex++;
                    }

                    start = i + 1;
                }
            }

            return tokens;
        }

        void PrintRegisters()
        {
            Console.WriteLine();
            Console.WriteLine("Virtual Registers:");
            Console.WriteLine("AX = " + AX);
            Console.WriteLine("BX = " + BX);
            Console.WriteLine("CX = " + CX);
            Console.WriteLine("Stack pointer = " + stackPointer);
            Console.WriteLine("IP = " + IP);
        }
    }

}
