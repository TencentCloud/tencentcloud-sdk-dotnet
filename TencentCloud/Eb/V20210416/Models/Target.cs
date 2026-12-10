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

namespace TencentCloud.Eb.V20210416.Models
{
    using System.Collections.Generic;

    public class Target : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>目标类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>事件集ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventBusId")]
        public string EventBusId{ get; set; }

        /// <summary>
        /// <p>目标ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetId")]
        public string TargetId{ get; set; }

        /// <summary>
        /// <p>目标描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetDescription")]
        public TargetDescription TargetDescription{ get; set; }

        /// <summary>
        /// <p>事件规则ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// <p>开启批量投递使能</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableBatchDelivery")]
        public bool? EnableBatchDelivery{ get; set; }

        /// <summary>
        /// <p>批量投递最长等待时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchTimeout")]
        public long? BatchTimeout{ get; set; }

        /// <summary>
        /// <p>批量投递最大事件条数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchEventCount")]
        public long? BatchEventCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "EventBusId", this.EventBusId);
            this.SetParamSimple(map, prefix + "TargetId", this.TargetId);
            this.SetParamObj(map, prefix + "TargetDescription.", this.TargetDescription);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "EnableBatchDelivery", this.EnableBatchDelivery);
            this.SetParamSimple(map, prefix + "BatchTimeout", this.BatchTimeout);
            this.SetParamSimple(map, prefix + "BatchEventCount", this.BatchEventCount);
        }
    }
}

