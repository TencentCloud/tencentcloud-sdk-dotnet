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

    public class CopyJobItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>需要复制的作业serial id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// <p>目标集群的cluster serial id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetClusterId")]
        public string TargetClusterId{ get; set; }

        /// <summary>
        /// <p>需要复制的作业名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceName")]
        public string SourceName{ get; set; }

        /// <summary>
        /// <p>新作业的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetName")]
        public string TargetName{ get; set; }

        /// <summary>
        /// <p>新作业的目录id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetFolderId")]
        public string TargetFolderId{ get; set; }

        /// <summary>
        /// <p>作业类型</p><p>枚举值：</p><ul><li>1： sql作业</li><li>2： jar作业</li><li>4： python作业</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobType")]
        public long? JobType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamSimple(map, prefix + "TargetClusterId", this.TargetClusterId);
            this.SetParamSimple(map, prefix + "SourceName", this.SourceName);
            this.SetParamSimple(map, prefix + "TargetName", this.TargetName);
            this.SetParamSimple(map, prefix + "TargetFolderId", this.TargetFolderId);
            this.SetParamSimple(map, prefix + "JobType", this.JobType);
        }
    }
}

