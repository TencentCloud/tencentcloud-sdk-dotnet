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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class DescribeVulCountByDatesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 需要查询最近几天的数据，需要都 -1后传入
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastDays")]
        public ulong?[] LastDays{ get; set; }

        /// <summary>
        /// 漏洞的分类: 1: web-cms漏洞 2:应用漏洞  4: Linux软件漏洞 5: Windows系统漏洞
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulCategory")]
        public ulong? VulCategory{ get; set; }

        /// <summary>
        /// 是否为应急漏洞筛选  是: yes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IfEmergency")]
        public string IfEmergency{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "LastDays.", this.LastDays);
            this.SetParamSimple(map, prefix + "VulCategory", this.VulCategory);
            this.SetParamSimple(map, prefix + "IfEmergency", this.IfEmergency);
        }
    }
}

