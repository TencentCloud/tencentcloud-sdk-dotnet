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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ScheduleStrategyForm : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>默认优先级 0-9</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultPriority")]
        public ulong? DefaultPriority{ get; set; }

        /// <summary>
        /// <p>排队策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueuePolicy")]
        public string QueuePolicy{ get; set; }

        /// <summary>
        /// <p>是否禁用抢占</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisablePreempt")]
        public bool? DisablePreempt{ get; set; }

        /// <summary>
        /// <p>可被抢占的任务类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreemptiveTaskTypes")]
        public string[] PreemptiveTaskTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DefaultPriority", this.DefaultPriority);
            this.SetParamSimple(map, prefix + "QueuePolicy", this.QueuePolicy);
            this.SetParamSimple(map, prefix + "DisablePreempt", this.DisablePreempt);
            this.SetParamArraySimple(map, prefix + "PreemptiveTaskTypes.", this.PreemptiveTaskTypes);
        }
    }
}

