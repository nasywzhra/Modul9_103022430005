using Modul9_103022430005;
using System;
using System.Collections.Generic;
using System.Text;

public class BankTransferConfig
{
    private const string ConfigFilePath = "bank_transfer_config.json";

    public string lang { get; set; } = "end";
    public Transfer transfer { get; set; }
    public string[] methods { get; set; }

    public  Confirmation confirmation { get; set; }

}
