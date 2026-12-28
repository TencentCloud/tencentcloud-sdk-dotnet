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

    public class CreateScheduledTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>工作空间 ID（通过listWorkSpaces接口获取）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>任务名称，最大 256 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>六段 cron 表达式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Schedule")]
        public string Schedule{ get; set; }

        /// <summary>
        /// <p>会话类型：1=数据分析，2=数据工程</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionType")]
        public long? SessionType{ get; set; }

        /// <summary>
        /// <p>调度类型：1=每天，2=间隔，3=单次</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleType")]
        public long? ScheduleType{ get; set; }

        /// <summary>
        /// <p>任务提示词（与 Prompts 二选一——结构化块模式下可不传本字段）</p><p>任务提示词</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// <p>分析空间 ID（可选，含数据分析任务；通过 listAnalysisSpaces 接口获取）。不传时，执行前由后端默认创建隐藏智能体；传了则必须是当前工作空间下存在的分析空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisSpaceId")]
        public string AnalysisSpaceId{ get; set; }

        /// <summary>
        /// <p>技能 ID 列表（通过listCustomSkills接口获取）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillIds")]
        public string SkillIds{ get; set; }

        /// <summary>
        /// <p>模型 ID（通过listAIModels接口获取）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }

        /// <summary>
        /// <p>上海时区本地零点的毫秒时间戳字符串；0 表示不传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>上海时区本地零点的毫秒时间戳字符串；0 表示不传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>mcpid列表（mcpconnectionid），通过listMcpConnectors接口获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MCPIds")]
        public string MCPIds{ get; set; }

        /// <summary>
        /// <p>本次新上传的文件列表，在 Prompt 中通过占位符 [file:FileId/Name] 引用；创建时一次性写入任务沙箱 /root/uploads/{FileId}/{Name}，不落库。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Files")]
        public ScheduledTaskFile[] Files{ get; set; }

        /// <summary>
        /// <p>标准时区，如 <code>Asia/Shanghai</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timezone")]
        [System.Obsolete]
        public string Timezone{ get; set; }

        /// <summary>
        /// <p>是否开启失败告警</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmEnabled")]
        public bool? AlarmEnabled{ get; set; }

        /// <summary>
        /// <p>告警渠道</p><p>参数格式：<code>AlarmEnabled=true</code> 时必填且必须是合法 JSON 数组（元素含 <code>notificationId</code>），≤512 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmChannels")]
        public string AlarmChannels{ get; set; }

        /// <summary>
        /// <p>结构化提示词块（与 ChatDataClaw prompt[] 对齐；与 Prompt 互斥，同传报错；文件类块的临时 URL 不可持久化，按 Name 与 Files 匹配转稳定引用）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompts")]
        public ScheduledTaskPromptBlock[] Prompts{ get; set; }

        /// <summary>
        /// <p>模板 Tags，英文逗号分隔，整体最多 256 字符；不传表示无标签。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string Tags{ get; set; }

        /// <summary>
        /// <p>调度时区（IANA，如 Asia/Shanghai）。不传时使用部署地域默认时区；与 Timezone 同传时必须同值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeZone")]
        public string TimeZone{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Schedule", this.Schedule);
            this.SetParamSimple(map, prefix + "SessionType", this.SessionType);
            this.SetParamSimple(map, prefix + "ScheduleType", this.ScheduleType);
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamSimple(map, prefix + "AnalysisSpaceId", this.AnalysisSpaceId);
            this.SetParamSimple(map, prefix + "SkillIds", this.SkillIds);
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "MCPIds", this.MCPIds);
            this.SetParamArrayObj(map, prefix + "Files.", this.Files);
            this.SetParamSimple(map, prefix + "Timezone", this.Timezone);
            this.SetParamSimple(map, prefix + "AlarmEnabled", this.AlarmEnabled);
            this.SetParamSimple(map, prefix + "AlarmChannels", this.AlarmChannels);
            this.SetParamArrayObj(map, prefix + "Prompts.", this.Prompts);
            this.SetParamSimple(map, prefix + "Tags", this.Tags);
            this.SetParamSimple(map, prefix + "TimeZone", this.TimeZone);
        }
    }
}

