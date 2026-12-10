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

    public class SchedulePolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务优先级，取值 p0~p9，p0 最高、p9 最低</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriorityClass")]
        public string PriorityClass{ get; set; }

        /// <summary>
        /// <p>异常重启次数</p><p>取值范围：[0, 100]</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackOffLimit")]
        public long? BackOffLimit{ get; set; }

        /// <summary>
        /// <p>是否支持跨资源组调度</p><p>默认值：false</p><p>开启后，任务调度策略中会带上跨资源组调度标记</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossResourceGroupScheduling")]
        public bool? CrossResourceGroupScheduling{ get; set; }

        /// <summary>
        /// <p>是否关闭任务失败作为重启触发条件</p><p>默认值：false</p><ul><li>取值含义：true 表示关闭任务失败触发，false 表示开启（默认，任务失败即重启）。</li><li>本字段单独为 true 不会关闭重启，仍为任务失败即重启。</li><li>只有与 CheckNodeFailureAsRestartTrigger 同时为 true，才改为节点故障触发（判定规则见该字段）。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableTaskFailureAsRestartTrigger")]
        public bool? DisableTaskFailureAsRestartTrigger{ get; set; }

        /// <summary>
        /// <p>是否开启节点故障作为重启触发条件</p><p>默认值：false</p><ul><li>取值含义：true 表示开启节点故障触发，false 表示关闭（默认）。</li><li>生效条件：需与 DisableTaskFailureAsRestartTrigger 同时为 true。</li><li>生效后行为：任务失败后先确认节点故障，确认后才重启，超时未确认则不重启。</li><li>未同时为 true 时（含本字段单独为 true）：任务失败即重启。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckNodeFailureAsRestartTrigger")]
        public bool? CheckNodeFailureAsRestartTrigger{ get; set; }

        /// <summary>
        /// <p>重启保留资源配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceReservationConfig")]
        public ResourceReservationConfig ResourceReservationConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PriorityClass", this.PriorityClass);
            this.SetParamSimple(map, prefix + "BackOffLimit", this.BackOffLimit);
            this.SetParamSimple(map, prefix + "CrossResourceGroupScheduling", this.CrossResourceGroupScheduling);
            this.SetParamSimple(map, prefix + "DisableTaskFailureAsRestartTrigger", this.DisableTaskFailureAsRestartTrigger);
            this.SetParamSimple(map, prefix + "CheckNodeFailureAsRestartTrigger", this.CheckNodeFailureAsRestartTrigger);
            this.SetParamObj(map, prefix + "ResourceReservationConfig.", this.ResourceReservationConfig);
        }
    }
}

