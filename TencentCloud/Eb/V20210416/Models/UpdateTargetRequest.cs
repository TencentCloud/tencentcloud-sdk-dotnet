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

    public class UpdateTargetRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 事件集ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventBusId")]
        public string EventBusId{ get; set; }

        /// <summary>
        /// 事件规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// 事件目标ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetId")]
        public string TargetId{ get; set; }

        /// <summary>
        /// 开启批量投递使能
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableBatchDelivery")]
        public bool? EnableBatchDelivery{ get; set; }

        /// <summary>
        /// 批量投递最长等待时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchTimeout")]
        public long? BatchTimeout{ get; set; }

        /// <summary>
        /// 批量投递最大事件条数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchEventCount")]
        public long? BatchEventCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EventBusId", this.EventBusId);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "TargetId", this.TargetId);
            this.SetParamSimple(map, prefix + "EnableBatchDelivery", this.EnableBatchDelivery);
            this.SetParamSimple(map, prefix + "BatchTimeout", this.BatchTimeout);
            this.SetParamSimple(map, prefix + "BatchEventCount", this.BatchEventCount);
        }
    }
}

