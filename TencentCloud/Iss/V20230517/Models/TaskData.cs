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

namespace TencentCloud.Iss.V20230517.Models
{
    using System.Collections.Generic;

    public class TaskData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 任务状态1:NEW,2:RUNNING,3:COMPLETED ,4:FAILED
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailReason")]
        public string FailReason{ get; set; }

        /// <summary>
        /// 进度（0-1）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public float? Progress{ get; set; }

        /// <summary>
        /// 任务操作类型，批量任务类型以Batch开头
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// 操作类型中文描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionZhDesc")]
        public string ActionZhDesc{ get; set; }

        /// <summary>
        /// 任务类型 1.简单 2.复杂 3.子任务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public long? TaskType{ get; set; }

        /// <summary>
        /// 任务资源id（复杂任务该字段无效）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// 总任务数（仅复杂任务有效）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

        /// <summary>
        /// 成功任务数（仅复杂任务有效）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessCount")]
        public long? SuccessCount{ get; set; }

        /// <summary>
        /// 失败任务数（仅复杂任务有效）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailCount")]
        public long? FailCount{ get; set; }

        /// <summary>
        /// 运行任务数（仅复杂任务有效）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningCount")]
        public long? RunningCount{ get; set; }

        /// <summary>
        /// 启动任务时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartedAt")]
        public string StartedAt{ get; set; }

        /// <summary>
        /// 创建任务时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// 更新任务时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }

        /// <summary>
        /// 任务运行时间，单位ms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Runtime")]
        public long? Runtime{ get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceId")]
        public string DeviceId{ get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// 通道ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        ///  通道名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelName")]
        public string ChannelName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "FailReason", this.FailReason);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "ActionZhDesc", this.ActionZhDesc);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "SuccessCount", this.SuccessCount);
            this.SetParamSimple(map, prefix + "FailCount", this.FailCount);
            this.SetParamSimple(map, prefix + "RunningCount", this.RunningCount);
            this.SetParamSimple(map, prefix + "StartedAt", this.StartedAt);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
            this.SetParamSimple(map, prefix + "Runtime", this.Runtime);
            this.SetParamSimple(map, prefix + "DeviceId", this.DeviceId);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ChannelName", this.ChannelName);
        }
    }
}

