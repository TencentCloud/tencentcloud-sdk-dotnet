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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class DescribeUserCosSnapshotListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>cos桶名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucket")]
        public string CosBucket{ get; set; }

        /// <summary>
        /// <p>bucket 桶下的备份路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasePath")]
        public string BasePath{ get; set; }

        /// <summary>
        /// <p>云上集群迁移集群名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterInstanceId")]
        public string ClusterInstanceId{ get; set; }

        /// <summary>
        /// <p>es 集群仓库</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PaasEsRepository")]
        public string PaasEsRepository{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CosBucket", this.CosBucket);
            this.SetParamSimple(map, prefix + "BasePath", this.BasePath);
            this.SetParamSimple(map, prefix + "ClusterInstanceId", this.ClusterInstanceId);
            this.SetParamSimple(map, prefix + "PaasEsRepository", this.PaasEsRepository);
        }
    }
}

