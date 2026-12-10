/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Mna.V20210119.Models
{
    using System.Collections.Generic;

    public class DeviceNetInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网络类型：<br>0:数据<br>1:Wi-Fi<br>2:有线</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>启用/禁用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEnable")]
        public bool? DataEnable{ get; set; }

        /// <summary>
        /// <p>上行限速，单位bps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UploadLimit")]
        public string UploadLimit{ get; set; }

        /// <summary>
        /// <p>下行限速，单位bps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownloadLimit")]
        public string DownloadLimit{ get; set; }

        /// <summary>
        /// <p>接收实时速率</p><p>单位：bps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataRx")]
        public ulong? DataRx{ get; set; }

        /// <summary>
        /// <p>发送实时速率</p><p>单位：bps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataTx")]
        public ulong? DataTx{ get; set; }

        /// <summary>
        /// <p>运营商类型：<br>1: 中国移动；<br>2: 中国电信;<br>3: 中国联通</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vendor")]
        public long? Vendor{ get; set; }

        /// <summary>
        /// <p>连接状态：<br>0:无连接<br>1:连接中<br>2:已连接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public long? State{ get; set; }

        /// <summary>
        /// <p>公网IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// <p>信号强度/单位：dbm</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignalStrength")]
        public long? SignalStrength{ get; set; }

        /// <summary>
        /// <p>数据网络类型：<br>-1 ：无效值<br>2：2G<br>3：3G<br>4：4G<br>5：5G</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rat")]
        public long? Rat{ get; set; }

        /// <summary>
        /// <p>网卡名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetInfoName")]
        public string NetInfoName{ get; set; }

        /// <summary>
        /// <p>下行实时速率（浮点数类型代替上一版本DataRx的整型）</p><p>单位：bps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownRate")]
        public float? DownRate{ get; set; }

        /// <summary>
        /// <p>上行实时速率（浮点数类型代替上一版本TxRate的整型）</p><p>单位：bps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpRate")]
        public float? UpRate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "DataEnable", this.DataEnable);
            this.SetParamSimple(map, prefix + "UploadLimit", this.UploadLimit);
            this.SetParamSimple(map, prefix + "DownloadLimit", this.DownloadLimit);
            this.SetParamSimple(map, prefix + "DataRx", this.DataRx);
            this.SetParamSimple(map, prefix + "DataTx", this.DataTx);
            this.SetParamSimple(map, prefix + "Vendor", this.Vendor);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "SignalStrength", this.SignalStrength);
            this.SetParamSimple(map, prefix + "Rat", this.Rat);
            this.SetParamSimple(map, prefix + "NetInfoName", this.NetInfoName);
            this.SetParamSimple(map, prefix + "DownRate", this.DownRate);
            this.SetParamSimple(map, prefix + "UpRate", this.UpRate);
        }
    }
}

