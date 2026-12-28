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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CreateLocalImageSyncTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>同步模式</p><p>枚举值：</p><ul><li>CLUSTER： 按集群同步</li><li>ALL： 全量同步</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public string SyncMode{ get; set; }

        /// <summary>
        /// <p>需要同步的集群CaMd5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCaMd5")]
        public string[] ClusterCaMd5{ get; set; }

        /// <summary>
        /// <p>排除同步的集群CaMd5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeClusterCaMd5")]
        public string[] ExcludeClusterCaMd5{ get; set; }

        /// <summary>
        /// <p>筛选项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public Filter Filter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "SyncMode", this.SyncMode);
            this.SetParamArraySimple(map, prefix + "ClusterCaMd5.", this.ClusterCaMd5);
            this.SetParamArraySimple(map, prefix + "ExcludeClusterCaMd5.", this.ExcludeClusterCaMd5);
            this.SetParamObj(map, prefix + "Filter.", this.Filter);
        }
    }
}

