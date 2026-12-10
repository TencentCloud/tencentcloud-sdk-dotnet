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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class DescribeIpAccessControlRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>域名，当操作对象为全局规则时，Domain参数应填写为&quot;global&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>计数标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public ulong? Count{ get; set; }

        /// <summary>
        /// <p>动作，40表示查询白名单，42表示查询黑名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionType")]
        public ulong? ActionType{ get; set; }

        /// <summary>
        /// <p>最小有效时间的时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VtsMin")]
        [System.Obsolete]
        public ulong? VtsMin{ get; set; }

        /// <summary>
        /// <p>最大有效时间的时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VtsMax")]
        [System.Obsolete]
        public ulong? VtsMax{ get; set; }

        /// <summary>
        /// <p>最小创建时间的时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CtsMin")]
        public ulong? CtsMin{ get; set; }

        /// <summary>
        /// <p>最大创建时间的时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CtsMax")]
        public ulong? CtsMax{ get; set; }

        /// <summary>
        /// <p>分页偏移量，取Limit整数倍。最小值为0，最大值= Total/Limit向上取整</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OffSet")]
        public ulong? OffSet{ get; set; }

        /// <summary>
        /// <p>每页返回的数量，默认为20</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>用于按数据来源过滤黑白名单记录，非必填（默认为空字符串，表示不过滤/查询全部）。 &quot;&quot; (空字符串)    ，不按来源过滤，返回所有记录（默认值） custom（自定义），用户在控制台手动添加的黑白名单规则 cc（CC 防护    ），由 CC 防护模块自动添加的 IP 黑白名单 bot（Bot 防护），由 Bot 防护模块自动添加的 IP 黑白名单 batch（批量域名防护），批量域名维度添加的黑白名单规则 batch-group（防护对象组），防护对象组维度添加的黑白名单规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// <p>排序参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string Sort{ get; set; }

        /// <summary>
        /// <p>IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// <p>生效状态，1表示生效中，2表示过期，0表示全部</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidStatus")]
        public long? ValidStatus{ get; set; }

        /// <summary>
        /// <p>最小有效时间的时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidTimeStampMin")]
        public string ValidTimeStampMin{ get; set; }

        /// <summary>
        /// <p>最大有效时间的时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidTimeStampMax")]
        public string ValidTimeStampMax{ get; set; }

        /// <summary>
        /// <p>规则ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public ulong? RuleId{ get; set; }

        /// <summary>
        /// <p>0表示全部，1表示永久生效，2表示定时生效，3表示周粒度生效，4表示月粒度生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimerType")]
        public long? TimerType{ get; set; }

        /// <summary>
        /// <p>查询的ip列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpList")]
        public string[] IpList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "ActionType", this.ActionType);
            this.SetParamSimple(map, prefix + "VtsMin", this.VtsMin);
            this.SetParamSimple(map, prefix + "VtsMax", this.VtsMax);
            this.SetParamSimple(map, prefix + "CtsMin", this.CtsMin);
            this.SetParamSimple(map, prefix + "CtsMax", this.CtsMax);
            this.SetParamSimple(map, prefix + "OffSet", this.OffSet);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Sort", this.Sort);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "ValidStatus", this.ValidStatus);
            this.SetParamSimple(map, prefix + "ValidTimeStampMin", this.ValidTimeStampMin);
            this.SetParamSimple(map, prefix + "ValidTimeStampMax", this.ValidTimeStampMax);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "TimerType", this.TimerType);
            this.SetParamArraySimple(map, prefix + "IpList.", this.IpList);
        }
    }
}

