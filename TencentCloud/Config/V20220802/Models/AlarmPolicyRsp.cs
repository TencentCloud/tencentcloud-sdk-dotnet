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

namespace TencentCloud.Config.V20220802.Models
{
    using System.Collections.Generic;

    public class AlarmPolicyRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 告警策略唯一标识id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmPolicyId")]
        public ulong? AlarmPolicyId{ get; set; }

        /// <summary>
        /// 策略名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 事件类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// 1：当前账号  2：多账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventScope")]
        public long?[] EventScope{ get; set; }

        /// <summary>
        /// 1：高风险  2：中风险 3：低风险
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public long?[] RiskLevel{ get; set; }

        /// <summary>
        /// 通知周期，1-7数字分别代表周一至周日
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoticePeriod")]
        public long?[] NoticePeriod{ get; set; }

        /// <summary>
        /// 通知时间段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoticeTime")]
        public string NoticeTime{ get; set; }

        /// <summary>
        /// 通知机制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotificationMechanism")]
        public string NotificationMechanism{ get; set; }

        /// <summary>
        /// 策略状态 1：启动  2：停止
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 策略描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AlarmPolicyId", this.AlarmPolicyId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArraySimple(map, prefix + "EventScope.", this.EventScope);
            this.SetParamArraySimple(map, prefix + "RiskLevel.", this.RiskLevel);
            this.SetParamArraySimple(map, prefix + "NoticePeriod.", this.NoticePeriod);
            this.SetParamSimple(map, prefix + "NoticeTime", this.NoticeTime);
            this.SetParamSimple(map, prefix + "NotificationMechanism", this.NotificationMechanism);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

