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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class DeleteClusterVirtualNodePoolRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群ID，通过DescribeClusters接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 节点池ID，通过DescribeNodePools接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodePoolIds")]
        public string[] NodePoolIds{ get; set; }

        /// <summary>
        /// 是否强制删除，在超级节点上有pod的情况下，如果选择非强制删除，则删除会失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Force")]
        public bool? Force{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamArraySimple(map, prefix + "NodePoolIds.", this.NodePoolIds);
            this.SetParamSimple(map, prefix + "Force", this.Force);
        }
    }
}

