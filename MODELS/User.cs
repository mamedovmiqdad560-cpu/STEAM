using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;

namespace STEAM.MODELS
{


    public class User
    {
        public int Id { get; set; }
        public string Nickname { get; set; }
        public UserStatus Status { get; set; }

        public Game CurrentGame { get; set; } 
        public ArrayList Friends { get; set; } = new ArrayList(); 
    }

}
