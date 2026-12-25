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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class AsyncTask : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>异步任务 ID。变配任务的 ID 由 ResizeSandboxInstance 接口返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>异步任务类型。SANDBOX_INSTANCE_RESIZE 表示沙箱实例变配。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// <p>任务关联的资源 ID。变配任务中为沙箱实例 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>任务创建时间，采用 RFC 3339 格式，使用 UTC 时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>任务结束时间，采用 RFC 3339 格式，使用 UTC 时间。任务尚未结束时不返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishTime")]
        public string FinishTime{ get; set; }

        /// <summary>
        /// <p>任务失败时返回的错误码和错误描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Error")]
        public AsyncTaskError Error{ get; set; }

        /// <summary>
        /// <p>与任务类型对应的执行详情。沙箱实例变配任务可查看 Resize 字段。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Details")]
        public AsyncTaskDetails Details{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "FinishTime", this.FinishTime);
            this.SetParamObj(map, prefix + "Error.", this.Error);
            this.SetParamObj(map, prefix + "Details.", this.Details);
        }
    }
}

