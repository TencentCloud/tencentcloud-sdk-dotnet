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

    public class ResourceGroupRunningJobInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// <p>任务 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>任务名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>任务运行实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskInstanceId")]
        public string TaskInstanceId{ get; set; }

        /// <summary>
        /// <p>占用资源的时长，单位秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningSeconds")]
        public long? RunningSeconds{ get; set; }

        /// <summary>
        /// <p>资源配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskResourceInfos")]
        public TaskResourceInfo[] TaskResourceInfos{ get; set; }

        /// <summary>
        /// <p>用户UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>子账号UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUin")]
        public string SubUin{ get; set; }

        /// <summary>
        /// <p>子账号名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUinName")]
        public string SubUinName{ get; set; }

        /// <summary>
        /// <p>GPU平均利用率</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskGpuUtilizationAvg")]
        public long? TaskGpuUtilizationAvg{ get; set; }

        /// <summary>
        /// <p>GPU最大利用率</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskGpuUtilizationMax")]
        public long? TaskGpuUtilizationMax{ get; set; }

        /// <summary>
        /// <p>资源组节点信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceSet")]
        public ResourceInstanceInfo[] InstanceSet{ get; set; }

        /// <summary>
        /// <p>任务创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>运行的pod的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodNames")]
        public string[] PodNames{ get; set; }

        /// <summary>
        /// <p>标签信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>任务所在的工作空间信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceBriefInfo")]
        public WorkspaceBriefInfo WorkspaceBriefInfo{ get; set; }

        /// <summary>
        /// <p>源头任务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalTaskId")]
        public string OriginalTaskId{ get; set; }

        /// <summary>
        /// <p>任务运行优先级 0-9（0 为最高），默认值为5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public ulong? Priority{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "TaskInstanceId", this.TaskInstanceId);
            this.SetParamSimple(map, prefix + "RunningSeconds", this.RunningSeconds);
            this.SetParamArrayObj(map, prefix + "TaskResourceInfos.", this.TaskResourceInfos);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "SubUin", this.SubUin);
            this.SetParamSimple(map, prefix + "SubUinName", this.SubUinName);
            this.SetParamSimple(map, prefix + "TaskGpuUtilizationAvg", this.TaskGpuUtilizationAvg);
            this.SetParamSimple(map, prefix + "TaskGpuUtilizationMax", this.TaskGpuUtilizationMax);
            this.SetParamArrayObj(map, prefix + "InstanceSet.", this.InstanceSet);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArraySimple(map, prefix + "PodNames.", this.PodNames);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamObj(map, prefix + "WorkspaceBriefInfo.", this.WorkspaceBriefInfo);
            this.SetParamSimple(map, prefix + "OriginalTaskId", this.OriginalTaskId);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
        }
    }
}

