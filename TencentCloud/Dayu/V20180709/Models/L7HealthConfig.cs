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

    public class L7HealthConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 转发协议，取值[http, https, http/https]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// 转发域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// =1表示开启；=0表示关闭
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public ulong? Enable{ get; set; }

        /// <summary>
        /// 检测间隔时间，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Interval")]
        public ulong? Interval{ get; set; }

        /// <summary>
        /// 异常判定次数，单位次
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KickNum")]
        public ulong? KickNum{ get; set; }

        /// <summary>
        /// 健康判定次数，单位次
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliveNum")]
        public ulong? AliveNum{ get; set; }

        /// <summary>
        /// 健康检查探测方法，可选HEAD或GET，默认为HEAD
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// 健康检查判定正常状态码，1xx =1, 2xx=2, 3xx=4, 4xx=8,5xx=16，多个状态码值加和
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusCode")]
        public ulong? StatusCode{ get; set; }

        /// <summary>
        /// 检查目录的URL，默认为/
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "Interval", this.Interval);
            this.SetParamSimple(map, prefix + "KickNum", this.KickNum);
            this.SetParamSimple(map, prefix + "AliveNum", this.AliveNum);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "StatusCode", this.StatusCode);
            this.SetParamSimple(map, prefix + "Url", this.Url);
        }
    }
}

