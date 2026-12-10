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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWAutoRouteConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>默认模型服务 ID，属于该实例。意图未命中、低于置信度阈值或识别失败时转发到这里。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultModelServiceId")]
        public string DefaultModelServiceId{ get; set; }

        /// <summary>
        /// <p>运行时意图识别使用的模型服务 ID，须属于当前网关。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentModelServiceId")]
        public string IntentModelServiceId{ get; set; }

        /// <summary>
        /// <p>至少 2 条，意图不能重复，目标至少覆盖 2 个不同的模型服务。规则条数上限按网关实例的 AutoRouteRuleCount 配额校验。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public AIGWAutoRouteRule[] Rules{ get; set; }

        /// <summary>
        /// <p>创建和修改必填，0～1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfidenceThreshold")]
        public float? ConfidenceThreshold{ get; set; }

        /// <summary>
        /// <p>默认模型服务名称。仅查询返回，保存时忽略。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultModelServiceName")]
        public string DefaultModelServiceName{ get; set; }

        /// <summary>
        /// <p>意图识别模型服务名称。仅查询返回，保存时忽略。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentModelServiceName")]
        public string IntentModelServiceName{ get; set; }

        /// <summary>
        /// <p>是否开启智能压缩，缺省 false。开启后平台按内置配置压缩工具结果内容，按内容形态自动选择压缩器，CCR 可找回原文；要求实例具备上下文压缩资格，不满足时返回 OperationDenied.OperationDenied。修改模型 API 时按完整替换，不传等同关闭；路由策略改为非 AUTO 时自动关闭。查询返回当前开关，生效进度见 CompressionStatus。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompressionEnabled")]
        public bool? CompressionEnabled{ get; set; }

        /// <summary>
        /// <p>智能压缩状态，只读，仅查询返回，提交时忽略。取值：Disabled 未开启；Enabling 开启中（资源准备与配置下发进行中）；Enabled 已生效；Disabling 关闭中；Failed 失败（原因见 CompressionError）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompressionStatus")]
        public string CompressionStatus{ get; set; }

        /// <summary>
        /// <p>智能压缩失败原因，只读，仅查询返回，提交时忽略。CompressionStatus 为 Failed 时为脱敏后的失败原因，最长 256 字符；其他状态为空字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompressionError")]
        public string CompressionError{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DefaultModelServiceId", this.DefaultModelServiceId);
            this.SetParamSimple(map, prefix + "IntentModelServiceId", this.IntentModelServiceId);
            this.SetParamArrayObj(map, prefix + "Rules.", this.Rules);
            this.SetParamSimple(map, prefix + "ConfidenceThreshold", this.ConfidenceThreshold);
            this.SetParamSimple(map, prefix + "DefaultModelServiceName", this.DefaultModelServiceName);
            this.SetParamSimple(map, prefix + "IntentModelServiceName", this.IntentModelServiceName);
            this.SetParamSimple(map, prefix + "CompressionEnabled", this.CompressionEnabled);
            this.SetParamSimple(map, prefix + "CompressionStatus", this.CompressionStatus);
            this.SetParamSimple(map, prefix + "CompressionError", this.CompressionError);
        }
    }
}

