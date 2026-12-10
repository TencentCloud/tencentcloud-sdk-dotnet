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

namespace TencentCloud.Dnspod.V20210323.Models
{
    using System.Collections.Generic;

    public class SubdomainAnalyticsInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>DATE:按天维度统计 HOUR:按小时维度统计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DnsFormat")]
        [System.Obsolete]
        public string DnsFormat{ get; set; }

        /// <summary>
        /// <p>当前统计周期解析量总计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DnsTotal")]
        [System.Obsolete]
        public ulong? DnsTotal{ get; set; }

        /// <summary>
        /// <p>当前查询的域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>当前统计周期开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartDate")]
        public string StartDate{ get; set; }

        /// <summary>
        /// <p>当前统计周期结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndDate")]
        public string EndDate{ get; set; }

        /// <summary>
        /// <p>当前统计的子域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Subdomain")]
        [System.Obsolete]
        public string Subdomain{ get; set; }

        /// <summary>
        /// <p>解析量数据格式</p><p>枚举值：</p><ul><li>DATE： 按天维度统计</li><li>HOUR： 按小时维度统计</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DNSFormat")]
        public string DNSFormat{ get; set; }

        /// <summary>
        /// <p>当前统计周期解析量总计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DNSTotal")]
        public ulong? DNSTotal{ get; set; }

        /// <summary>
        /// <p>当前统计的子域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubDomain")]
        public string SubDomain{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DnsFormat", this.DnsFormat);
            this.SetParamSimple(map, prefix + "DnsTotal", this.DnsTotal);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "StartDate", this.StartDate);
            this.SetParamSimple(map, prefix + "EndDate", this.EndDate);
            this.SetParamSimple(map, prefix + "Subdomain", this.Subdomain);
            this.SetParamSimple(map, prefix + "DNSFormat", this.DNSFormat);
            this.SetParamSimple(map, prefix + "DNSTotal", this.DNSTotal);
            this.SetParamSimple(map, prefix + "SubDomain", this.SubDomain);
        }
    }
}

