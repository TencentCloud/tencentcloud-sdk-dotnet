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

    public class ScheduledTaskDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>定时任务唯一标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduledTaskId")]
        public string ScheduledTaskId{ get; set; }

        /// <summary>
        /// <p>任务名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>任务提示词</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// <p>六段 cron 表达式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Schedule")]
        public string Schedule{ get; set; }

        /// <summary>
        /// <p>任务状态：1=ACTIVE，2=PAUSED</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>会话类型：1=数据分析，2=数据工程</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionType")]
        public long? SessionType{ get; set; }

        /// <summary>
        /// <p>分析空间 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisSpaceId")]
        public string AnalysisSpaceId{ get; set; }

        /// <summary>
        /// <p>工作空间 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>创建人 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUserUin")]
        public string CreateUserUin{ get; set; }

        /// <summary>
        /// <p>创建时间，毫秒级 Unix 时间戳字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>最近修改时间，毫秒级 Unix 时间戳字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>生效开始时间，上海时区本地零点的毫秒时间戳字符串；0 表示不传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>生效结束时间，上海时区本地零点的毫秒时间戳字符串；0 表示不传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>技能 ID 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillIds")]
        public string SkillIds{ get; set; }

        /// <summary>
        /// <p>模型 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }

        /// <summary>
        /// <p>调度类型：1=每天，2=间隔，3=单次</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleType")]
        public long? ScheduleType{ get; set; }

        /// <summary>
        /// <p>最近修改人 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateUserUin")]
        public string UpdateUserUin{ get; set; }

        /// <summary>
        /// <p>mcpId列表（逗号分隔）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MCPIds")]
        public string MCPIds{ get; set; }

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
        /// <p>告警渠道</p><p>参数格式：合法 JSON 数组（元素含 <code>notificationId</code>），≤512 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmChannels")]
        public string AlarmChannels{ get; set; }

        /// <summary>
        /// 结构化提示词块（块模式返回原始存储态：resource_link/image 块 Uri 为空、展示靠 Name/MimeType/MetaJson；外链块 Uri 为原值；string 模式不返回）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompts")]
        public ScheduledTaskPromptBlock[] Prompts{ get; set; }

        /// <summary>
        /// <p>任务标签，英文逗号分隔；无标签时为空。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string Tags{ get; set; }

        /// <summary>
        /// <p>实际生效的调度时区（IANA，如 Asia/Shanghai）。兼容期内与 Timezone 返回同值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeZone")]
        public string TimeZone{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScheduledTaskId", this.ScheduledTaskId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamSimple(map, prefix + "Schedule", this.Schedule);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SessionType", this.SessionType);
            this.SetParamSimple(map, prefix + "AnalysisSpaceId", this.AnalysisSpaceId);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "CreateUserUin", this.CreateUserUin);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "SkillIds", this.SkillIds);
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamSimple(map, prefix + "ScheduleType", this.ScheduleType);
            this.SetParamSimple(map, prefix + "UpdateUserUin", this.UpdateUserUin);
            this.SetParamSimple(map, prefix + "MCPIds", this.MCPIds);
            this.SetParamSimple(map, prefix + "Timezone", this.Timezone);
            this.SetParamSimple(map, prefix + "AlarmEnabled", this.AlarmEnabled);
            this.SetParamSimple(map, prefix + "AlarmChannels", this.AlarmChannels);
            this.SetParamArrayObj(map, prefix + "Prompts.", this.Prompts);
            this.SetParamSimple(map, prefix + "Tags", this.Tags);
            this.SetParamSimple(map, prefix + "TimeZone", this.TimeZone);
        }
    }
}

