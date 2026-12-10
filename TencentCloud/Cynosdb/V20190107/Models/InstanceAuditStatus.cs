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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class InstanceAuditStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 审计状态。ON-表示审计已开启，OFF-表示审计关闭。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditStatus")]
        public string AuditStatus{ get; set; }

        /// <summary>
        /// 日志保留时长。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogExpireDay")]
        public ulong? LogExpireDay{ get; set; }

        /// <summary>
        /// 高频存储时长。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLogExpireDay")]
        public ulong? HighLogExpireDay{ get; set; }

        /// <summary>
        /// 低频存储时长。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowLogExpireDay")]
        public ulong? LowLogExpireDay{ get; set; }

        /// <summary>
        /// 日志存储量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingAmount")]
        public float? BillingAmount{ get; set; }

        /// <summary>
        /// 高频存储量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighRealStorage")]
        public float? HighRealStorage{ get; set; }

        /// <summary>
        /// 低频存储量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowRealStorage")]
        public float? LowRealStorage{ get; set; }

        /// <summary>
        /// 是否为全审计。true-表示全审计。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditAll")]
        public bool? AuditAll{ get; set; }

        /// <summary>
        /// 审计开通时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAt")]
        public string CreateAt{ get; set; }

        /// <summary>
        /// 实例相关信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceInfo")]
        public AuditInstanceInfo InstanceInfo{ get; set; }

        /// <summary>
        /// 总存储量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealStorage")]
        public float? RealStorage{ get; set; }

        /// <summary>
        /// 实例所应用的规则模板。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleTemplateIds")]
        public string[] RuleTemplateIds{ get; set; }

        /// <summary>
        /// 是否开启日志投递：ON，OFF
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deliver")]
        public string Deliver{ get; set; }

        /// <summary>
        /// 日志投递类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeliverSummary")]
        public DeliverSummary[] DeliverSummary{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "AuditStatus", this.AuditStatus);
            this.SetParamSimple(map, prefix + "LogExpireDay", this.LogExpireDay);
            this.SetParamSimple(map, prefix + "HighLogExpireDay", this.HighLogExpireDay);
            this.SetParamSimple(map, prefix + "LowLogExpireDay", this.LowLogExpireDay);
            this.SetParamSimple(map, prefix + "BillingAmount", this.BillingAmount);
            this.SetParamSimple(map, prefix + "HighRealStorage", this.HighRealStorage);
            this.SetParamSimple(map, prefix + "LowRealStorage", this.LowRealStorage);
            this.SetParamSimple(map, prefix + "AuditAll", this.AuditAll);
            this.SetParamSimple(map, prefix + "CreateAt", this.CreateAt);
            this.SetParamObj(map, prefix + "InstanceInfo.", this.InstanceInfo);
            this.SetParamSimple(map, prefix + "RealStorage", this.RealStorage);
            this.SetParamArraySimple(map, prefix + "RuleTemplateIds.", this.RuleTemplateIds);
            this.SetParamSimple(map, prefix + "Deliver", this.Deliver);
            this.SetParamArrayObj(map, prefix + "DeliverSummary.", this.DeliverSummary);
        }
    }
}

