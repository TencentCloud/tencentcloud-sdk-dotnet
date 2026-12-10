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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class CopyJobsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 复制明细列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobItems")]
        public CopyJobItem[] JobItems{ get; set; }

        /// <summary>
        /// 工作空间 SerialId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkSpaceId")]
        public string WorkSpaceId{ get; set; }

        /// <summary>
        /// 目标工作空间 SerialId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetWorkspaceId")]
        public string TargetWorkspaceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "JobItems.", this.JobItems);
            this.SetParamSimple(map, prefix + "WorkSpaceId", this.WorkSpaceId);
            this.SetParamSimple(map, prefix + "TargetWorkspaceId", this.TargetWorkspaceId);
        }
    }
}

