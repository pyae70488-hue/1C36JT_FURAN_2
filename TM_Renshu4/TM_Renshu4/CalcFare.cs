using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TM_Renshu4
{
    internal class CalcFare
    {
        // 駅の場所の、大阪難波駅(A01)からの距離
        // 大阪難波駅(A01)を0番から順に、生駒駅(A17)を16番にしている
        private readonly double[] distance 
            = [0.0, 0.8, 2.0, 3.1, 4.8, 6.1, 6.9, 7.7, 8.5, 10.2, 11.1, 11.9, 13.1, 14.4, 15.1, 16.2, 20.3];

        /// <summary>
        /// 運賃を計算します
        /// </summary>
        /// <param name="on">乗車駅の駅コード</param>
        /// <param name="off">降車駅の駅コード</param>
        /// <param name="isChild">子どもかどうか</param>
        /// <returns>運賃</returns>
        /// <exception cref="ArgumentException">引数にエラーがあった</exception>
        public int GetFare(string on, string off, bool isChild)
        {
            // 引数チェック　駅コードは3文字で、奈良線（Aから始まる駅）以外はエラー
            if (on.Length != 3 || off.Length != 3 || !on.StartsWith('A') || !off.StartsWith('A'))
            {
                throw new ArgumentException();
            }

            // 距離を求めるため、駅の番号を求め、1を引いてdistance配列のインデックスに変換
            int onIdx = int.Parse(on.Substring(1)) - 1;
            int offIdx = int.Parse(off.Substring(1)) - 1;

            // 駅間の距離を計算
            double dist = distance[offIdx] - distance[onIdx];

            // 計算結果が負の値になる場合（生駒→大阪難波方面に乗った場合）は正の数に変換
            if (dist < 0)
            {
                dist *= -1;
            }

            // 距離によって運賃を計算
            int fare = dist switch
            {
                <= 3.0 => 180,  // 3kmまでは180円
                <= 6.0 => 240,  // 6kmまでは240円
                <= 10.0 => 300, // 10kmまでは300円
                <= 14.0 => 360, // 14kmまでは360円
                <= 18.0 => 430, // 18kmまでは430円
                _ => 490        // 18km以上は490円（計算できるのは大阪難波～生駒まで）
            };

            // 子どもの場合の計算
            if (isChild)
            {
                fare /= 2;

                // 端数が出た場合は10円に切り上げる
                if (fare % 10 != 0)
                {
                    fare += 5;
                }
            }

            return fare;
        }
    }
}
