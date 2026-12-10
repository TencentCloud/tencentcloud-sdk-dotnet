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

namespace TencentCloud.Workbuddyenterprise.V20260709.Models
{
    using System.Collections.Generic;

    public class MessageEventToolCall : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>调用ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolCallId")]
        public string ToolCallId{ get; set; }

        /// <summary>
        /// <p>工具名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolName")]
        public string ToolName{ get; set; }

        /// <summary>
        /// <p>状态 PENDING/IN_PROGRESS/SUCCEEDED/FAILED</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>工具调用Input（已递归脱敏，JSON 字符串）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Input")]
        public string Input{ get; set; }

        /// <summary>
        /// <p>工具调用Output（已递归脱敏，JSON 字符串）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Output")]
        public string Output{ get; set; }

        /// <summary>
        /// <p>结束时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndedAt")]
        public string EndedAt{ get; set; }

        /// <summary>
        /// <p>耗时毫秒</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationMs")]
        public long? DurationMs{ get; set; }

        /// <summary>
        /// <p>调用开始时间（RFC3339 格式）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartedAt")]
        public string StartedAt{ get; set; }

        /// <summary>
        /// 本次调用对应的业务专家 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpertId")]
        public string ExpertId{ get; set; }

        /// <summary>
        /// 本次调用对应的专家名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpertName")]
        public string ExpertName{ get; set; }

        /// <summary>
        /// 执行时解析到的专家资源版本。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpertVersion")]
        public string ExpertVersion{ get; set; }

        /// <summary>
        /// CBC 子代理执行实例 ID，可用于查询该次专家调用的消息事件。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAgentId")]
        public string SubAgentId{ get; set; }

        /// <summary>
        /// CBC 子代理定义名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAgentName")]
        public string SubAgentName{ get; set; }

        /// <summary>
        /// 父会话中触发本次子代理执行的工具调用 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentToolCallId")]
        public string ParentToolCallId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ToolCallId", this.ToolCallId);
            this.SetParamSimple(map, prefix + "ToolName", this.ToolName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Input", this.Input);
            this.SetParamSimple(map, prefix + "Output", this.Output);
            this.SetParamSimple(map, prefix + "EndedAt", this.EndedAt);
            this.SetParamSimple(map, prefix + "DurationMs", this.DurationMs);
            this.SetParamSimple(map, prefix + "StartedAt", this.StartedAt);
            this.SetParamSimple(map, prefix + "ExpertId", this.ExpertId);
            this.SetParamSimple(map, prefix + "ExpertName", this.ExpertName);
            this.SetParamSimple(map, prefix + "ExpertVersion", this.ExpertVersion);
            this.SetParamSimple(map, prefix + "SubAgentId", this.SubAgentId);
            this.SetParamSimple(map, prefix + "SubAgentName", this.SubAgentName);
            this.SetParamSimple(map, prefix + "ParentToolCallId", this.ParentToolCallId);
        }
    }
}

