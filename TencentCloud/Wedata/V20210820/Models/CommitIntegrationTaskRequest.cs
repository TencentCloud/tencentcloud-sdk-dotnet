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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class CommitIntegrationTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>项目id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>0.仅提交，1.立即启动，2.停止线上作业，丢弃作业状态数据，重新启动运行，3.暂停线上作业，保留作业状态数据，继续运行，4.保留作业状态数据，继续运行</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommitType")]
        public long? CommitType{ get; set; }

        /// <summary>
        /// <p>实时任务 201   离线任务 202  默认实时任务</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public ulong? TaskType{ get; set; }

        /// <summary>
        /// <p>额外参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtConfig")]
        public RecordField[] ExtConfig{ get; set; }

        /// <summary>
        /// <p>提交版本描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionDesc")]
        public string VersionDesc{ get; set; }

        /// <summary>
        /// <p>提交版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceVersion")]
        public long? InstanceVersion{ get; set; }

        /// <summary>
        /// <p>前端操作类型描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventDesc")]
        public string EventDesc{ get; set; }

        /// <summary>
        /// <p>提交时任务状态</p><p>枚举值：</p><ul><li>3： 运行中</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentStatus")]
        public long? CurrentStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "CommitType", this.CommitType);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamArrayObj(map, prefix + "ExtConfig.", this.ExtConfig);
            this.SetParamSimple(map, prefix + "VersionDesc", this.VersionDesc);
            this.SetParamSimple(map, prefix + "InstanceVersion", this.InstanceVersion);
            this.SetParamSimple(map, prefix + "EventDesc", this.EventDesc);
            this.SetParamSimple(map, prefix + "CurrentStatus", this.CurrentStatus);
        }
    }
}

