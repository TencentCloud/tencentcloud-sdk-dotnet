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

    public class ModifyReverseShellRulesAggregationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则ID(新增时请留空)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// 客户端ID数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuids")]
        public string[] Uuids{ get; set; }

        /// <summary>
        /// 主机IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostIp")]
        public string HostIp{ get; set; }

        /// <summary>
        /// 目标IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestIp")]
        public string DestIp{ get; set; }

        /// <summary>
        /// 目标端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestPort")]
        public string DestPort{ get; set; }

        /// <summary>
        /// 进程名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessName")]
        public string ProcessName{ get; set; }

        /// <summary>
        /// 是否全局规则(默认否)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsGlobal")]
        public ulong? IsGlobal{ get; set; }

        /// <summary>
        /// 事件列表和详情点击加白时关联的事件id (新增规则时请留空)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventId")]
        public ulong? EventId{ get; set; }

        /// <summary>
        /// 加白方式， 0:常规加白 1:正则加白
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WhiteType")]
        public ulong? WhiteType{ get; set; }

        /// <summary>
        /// 正则表达式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleRegexp")]
        public string RuleRegexp{ get; set; }

        /// <summary>
        /// 处理历史事件， 0:不处理 1:处理
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandleHistory")]
        public ulong? HandleHistory{ get; set; }

        /// <summary>
        /// 批次id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupID")]
        public string GroupID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamArraySimple(map, prefix + "Uuids.", this.Uuids);
            this.SetParamSimple(map, prefix + "HostIp", this.HostIp);
            this.SetParamSimple(map, prefix + "DestIp", this.DestIp);
            this.SetParamSimple(map, prefix + "DestPort", this.DestPort);
            this.SetParamSimple(map, prefix + "ProcessName", this.ProcessName);
            this.SetParamSimple(map, prefix + "IsGlobal", this.IsGlobal);
            this.SetParamSimple(map, prefix + "EventId", this.EventId);
            this.SetParamSimple(map, prefix + "WhiteType", this.WhiteType);
            this.SetParamSimple(map, prefix + "RuleRegexp", this.RuleRegexp);
            this.SetParamSimple(map, prefix + "HandleHistory", this.HandleHistory);
            this.SetParamSimple(map, prefix + "GroupID", this.GroupID);
        }
    }
}

