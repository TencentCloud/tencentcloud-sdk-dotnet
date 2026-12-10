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

    public class ClientClusterManagerNodeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 客户端节点IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeIp")]
        public string NodeIp{ get; set; }

        /// <summary>
        /// 节点Instance Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeInstanceId")]
        public string NodeInstanceId{ get; set; }

        /// <summary>
        /// 初始密码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitialPassword")]
        public string InitialPassword{ get; set; }

        /// <summary>
        /// 所属集群id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NodeIp", this.NodeIp);
            this.SetParamSimple(map, prefix + "NodeInstanceId", this.NodeInstanceId);
            this.SetParamSimple(map, prefix + "InitialPassword", this.InitialPassword);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
        }
    }
}

