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

    public class BatchDeleteOpsTasksRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 批量删除的任务TaskId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskIdList")]
        public string[] TaskIdList{ get; set; }

        /// <summary>
        /// true : 删除后下游任务可正常运行
        /// false：删除后下游任务不可运行
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteMode")]
        public bool? DeleteMode{ get; set; }

        /// <summary>
        /// true：通知下游任务责任人
        /// false:  不通知下游任务责任人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableNotify")]
        public bool? EnableNotify{ get; set; }

        /// <summary>
        /// 项目Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// 删除任务时是否删除脚本文件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteScript")]
        public bool? DeleteScript{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "TaskIdList.", this.TaskIdList);
            this.SetParamSimple(map, prefix + "DeleteMode", this.DeleteMode);
            this.SetParamSimple(map, prefix + "EnableNotify", this.EnableNotify);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "DeleteScript", this.DeleteScript);
        }
    }
}

