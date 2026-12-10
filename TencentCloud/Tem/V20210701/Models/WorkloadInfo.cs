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

namespace TencentCloud.Tem.V20210701.Models
{
    using System.Collections.Generic;

    public class WorkloadInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资源 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 应用名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationName")]
        public string ApplicationName{ get; set; }

        /// <summary>
        /// 版本名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionName")]
        public string VersionName{ get; set; }

        /// <summary>
        /// Ready实例数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadyReplicas")]
        public long? ReadyReplicas{ get; set; }

        /// <summary>
        /// 实例数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Replicas")]
        public long? Replicas{ get; set; }

        /// <summary>
        /// Updated实例数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedReplicas")]
        public long? UpdatedReplicas{ get; set; }

        /// <summary>
        /// UpdatedReady实例数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedReadyReplicas")]
        public long? UpdatedReadyReplicas{ get; set; }

        /// <summary>
        /// 更新版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateRevision")]
        public string UpdateRevision{ get; set; }

        /// <summary>
        /// 当前版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentRevision")]
        public string CurrentRevision{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ApplicationName", this.ApplicationName);
            this.SetParamSimple(map, prefix + "VersionName", this.VersionName);
            this.SetParamSimple(map, prefix + "ReadyReplicas", this.ReadyReplicas);
            this.SetParamSimple(map, prefix + "Replicas", this.Replicas);
            this.SetParamSimple(map, prefix + "UpdatedReplicas", this.UpdatedReplicas);
            this.SetParamSimple(map, prefix + "UpdatedReadyReplicas", this.UpdatedReadyReplicas);
            this.SetParamSimple(map, prefix + "UpdateRevision", this.UpdateRevision);
            this.SetParamSimple(map, prefix + "CurrentRevision", this.CurrentRevision);
        }
    }
}

