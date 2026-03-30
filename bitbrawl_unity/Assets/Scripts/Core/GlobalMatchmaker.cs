using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Core.Network.Interface;
using Quantum;
using UniRx;


public sealed class GlobalMatchmaker
{
    public IMatchmaker matchmaker; 

    public GlobalMatchmaker()
    {

    }
    private static GlobalMatchmaker instance = null;
    public static GlobalMatchmaker Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new GlobalMatchmaker();
            }
            return instance;
        }
    }
}