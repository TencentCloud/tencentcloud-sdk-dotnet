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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class UpdateScheduledTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>工作空间 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>定时任务唯一标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduledTaskId")]
        public string ScheduledTaskId{ get; set; }

        /// <summary>
        /// <p>本次编辑新上传的文件列表，在 Prompt 中通过占位符 [file:FileId/Name] 引用；只需传本次新增的文件，历史文件已在沙箱中无需重传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Files")]
        public ScheduledTaskFile[] Files{ get; set; }

        /// <summary>
        /// <p>标准时区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timezone")]
        [System.Obsolete]
        public string Timezone{ get; set; }

        /// <summary>
        /// <p>失败告警开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmEnabled")]
        public bool? AlarmEnabled{ get; set; }

        /// <summary>
        /// <p>告警渠道</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmChannels")]
        public string AlarmChannels{ get; set; }

        /// <summary>
        /// <p>结构化提示词块（PATCH：非空数组=块模式全量替换并按块引用重算附件；空/未传=不更新；与 Prompt 互斥）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompts")]
        public ScheduledTaskPromptBlock[] Prompts{ get; set; }

        /// <summary>
        /// <p>分析空间 ID（不传=保持原值；传空串=解除绑定，数据分析任务解除后执行时默认使用隐藏智能体；非空=改为该分析空间，须为当前工作空间下存在的分析空间）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisSpaceId")]
        public string AnalysisSpaceId{ get; set; }

        /// <summary>
        /// <p>调度时区（IANA，如 Asia/Shanghai）。不传保持原值，空串恢复部署地域默认时区；与 Timezone 同传时必须同值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeZone")]
        public string TimeZone{ get; set; }

        /// <summary>
        /// <p>任务标签（英文逗号分隔，最多 256 字符，不含控制字符；不传保留，空串清空，非空覆盖）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "ScheduledTaskId", this.ScheduledTaskId);
            this.SetParamArrayObj(map, prefix + "Files.", this.Files);
            this.SetParamSimple(map, prefix + "Timezone", this.Timezone);
            this.SetParamSimple(map, prefix + "AlarmEnabled", this.AlarmEnabled);
            this.SetParamSimple(map, prefix + "AlarmChannels", this.AlarmChannels);
            this.SetParamArrayObj(map, prefix + "Prompts.", this.Prompts);
            this.SetParamSimple(map, prefix + "AnalysisSpaceId", this.AnalysisSpaceId);
            this.SetParamSimple(map, prefix + "TimeZone", this.TimeZone);
            this.SetParamSimple(map, prefix + "Tags", this.Tags);
        }
    }
}

