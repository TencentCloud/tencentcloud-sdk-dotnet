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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class CloudAppVersionItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>版本名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionName")]
        public string VersionName{ get; set; }

        /// <summary>
        /// <p>构建方式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildType")]
        public string BuildType{ get; set; }

        /// <summary>
        /// <p>构建Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildId")]
        public string BuildId{ get; set; }

        /// <summary>
        /// <p>构建状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>框架名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Framework")]
        public string Framework{ get; set; }

        /// <summary>
        /// <p>构建配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StaticConfig")]
        public StaticConfig StaticConfig{ get; set; }

        /// <summary>
        /// <p>构建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildTime")]
        public string BuildTime{ get; set; }

        /// <summary>
        /// <p>构建步骤</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Steps")]
        public BuildStepStatus[] Steps{ get; set; }

        /// <summary>
        /// <p>服务版本部署快照</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Snapshot")]
        public string Snapshot{ get; set; }

        /// <summary>
        /// <p>服务版本域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionDomain")]
        public string VersionDomain{ get; set; }

        /// <summary>
        /// <p>服务版本流量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficPercent")]
        public ulong? TrafficPercent{ get; set; }

        /// <summary>
        /// <p>服务资源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public CloudAppResourceItem[] Resources{ get; set; }

        /// <summary>
        /// <p>服务产物列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Artifacts")]
        public BuildArtifactInfo[] Artifacts{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VersionName", this.VersionName);
            this.SetParamSimple(map, prefix + "BuildType", this.BuildType);
            this.SetParamSimple(map, prefix + "BuildId", this.BuildId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Framework", this.Framework);
            this.SetParamObj(map, prefix + "StaticConfig.", this.StaticConfig);
            this.SetParamSimple(map, prefix + "BuildTime", this.BuildTime);
            this.SetParamArrayObj(map, prefix + "Steps.", this.Steps);
            this.SetParamSimple(map, prefix + "Snapshot", this.Snapshot);
            this.SetParamSimple(map, prefix + "VersionDomain", this.VersionDomain);
            this.SetParamSimple(map, prefix + "TrafficPercent", this.TrafficPercent);
            this.SetParamArrayObj(map, prefix + "Resources.", this.Resources);
            this.SetParamArrayObj(map, prefix + "Artifacts.", this.Artifacts);
        }
    }
}

