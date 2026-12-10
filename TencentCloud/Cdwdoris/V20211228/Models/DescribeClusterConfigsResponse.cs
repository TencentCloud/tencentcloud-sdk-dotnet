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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class DescribeClusterConfigsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 返回实例的配置文件相关的信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterConfList")]
        public ClusterConfigsInfoFromEMR[] ClusterConfList{ get; set; }

        /// <summary>
        /// 返回当前内核版本 如果不存在则返回空字符串
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildVersion")]
        public string BuildVersion{ get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMsg")]
        public string ErrorMsg{ get; set; }

        /// <summary>
        /// 是否包含CN节点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasCN")]
        public bool? HasCN{ get; set; }

        /// <summary>
        /// 实例已经存在的jar包列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExistingJarConfList")]
        public ClusterConfigsInfoFromEMR[] ExistingJarConfList{ get; set; }

        /// <summary>
        /// ipdb的文件大小 byte
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPDBFileSizeLimit")]
        public string IPDBFileSizeLimit{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "ClusterConfList.", this.ClusterConfList);
            this.SetParamSimple(map, prefix + "BuildVersion", this.BuildVersion);
            this.SetParamSimple(map, prefix + "ErrorMsg", this.ErrorMsg);
            this.SetParamSimple(map, prefix + "HasCN", this.HasCN);
            this.SetParamArrayObj(map, prefix + "ExistingJarConfList.", this.ExistingJarConfList);
            this.SetParamSimple(map, prefix + "IPDBFileSizeLimit", this.IPDBFileSizeLimit);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

