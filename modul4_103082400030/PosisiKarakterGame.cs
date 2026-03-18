using System;
using System.Collections.Generic;
using System.Text;

namespace modul4_103082400030
{
    public class PosisiKarakterGame
    {
        public enum State
        {
            Berdiri,
            Jongkok,
            Tengkurap,
            Terbang
        }

        private State currentState;
        public PosisiKarakterGame()
        {
            currentState = State.Berdiri;
            Console.WriteLine("State awal: Berdiri");
        }

        public void TombolW()
        {
            Console.WriteLine("tombol arah atas ditekan");

            switch (currentState)
            {
                case State.Berdiri:
                    currentState = State.Terbang;
                    break;

                case State.Jongkok:
                    currentState = State.Berdiri;
                    break;

                case State.Tengkurap:
                    currentState = State.Jongkok;
                    break;

                case State.Terbang:
                    break;
            }

            PrintState();
        }

        public void TombolS()
        {
            Console.WriteLine("tombol arah bawah ditekan");

            switch (currentState)
            {
                case State.Berdiri:
                    currentState = State.Jongkok;
                    break;

                case State.Jongkok:
                    currentState = State.Tengkurap;
                    break;

                case State.Terbang:
                    currentState = State.Berdiri;
                    break;

                case State.Tengkurap:
                    break;
            }

            PrintState();
        }

        public void TombolX()
        {
            switch (currentState)
            {
                case State.Terbang:
                    currentState = State.Jongkok;
                    break;
            }

            PrintState();
        }

        private void PrintState()
        {
            Console.WriteLine("State sekarang: " + currentState);
            Console.WriteLine("----------------------");
        }
    }
}