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

namespace TencentCloud.Dayu.V20180709.Models
{
    using System.Collections.Generic;

    public class DDoSAttackSourceRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 攻击源ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcIp")]
        public string SrcIp{ get; set; }

        /// <summary>
        /// 省份（国内有效，不包含港澳台）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Province")]
        public string Province{ get; set; }

        /// <summary>
        /// 国家
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nation")]
        public string Nation{ get; set; }

        /// <summary>
        /// 累计攻击包量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PacketSum")]
        public ulong? PacketSum{ get; set; }

        /// <summary>
        /// 累计攻击流量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PacketLen")]
        public ulong? PacketLen{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SrcIp", this.SrcIp);
            this.SetParamSimple(map, prefix + "Province", this.Province);
            this.SetParamSimple(map, prefix + "Nation", this.Nation);
            this.SetParamSimple(map, prefix + "PacketSum", this.PacketSum);
            this.SetParamSimple(map, prefix + "PacketLen", this.PacketLen);
        }
    }
}

