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

namespace TencentCloud.Goosefs.V20220519.Models
{
    using System.Collections.Generic;

    public class BatchDeleteClientNodesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文件系统id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// 删除的客户端节点列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientNodes")]
        public LinuxNodeAttribute[] ClientNodes{ get; set; }

        /// <summary>
        /// 是否单集群，默认是false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SingleClusterFlag")]
        public bool? SingleClusterFlag{ get; set; }

        /// <summary>
        /// 客户端集群id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamArrayObj(map, prefix + "ClientNodes.", this.ClientNodes);
            this.SetParamSimple(map, prefix + "SingleClusterFlag", this.SingleClusterFlag);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
        }
    }
}

