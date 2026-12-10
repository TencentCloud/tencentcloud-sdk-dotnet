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

namespace TencentCloud.Tdmq.V20200217.Models
{
    using System.Collections.Generic;

    public class DescribeRocketMQClustersRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 偏移量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 限制数目
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 按照集群ID关键字搜索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdKeyword")]
        public string IdKeyword{ get; set; }

        /// <summary>
        /// 按照集群名称关键字搜索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameKeyword")]
        public string NameKeyword{ get; set; }

        /// <summary>
        /// 集群ID列表过滤
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterIdList")]
        public string[] ClusterIdList{ get; set; }

        /// <summary>
        /// 标签过滤查找时，需要设置为true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTagFilter")]
        public bool? IsTagFilter{ get; set; }

        /// <summary>
        /// 过滤器。目前支持标签过滤。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "IdKeyword", this.IdKeyword);
            this.SetParamSimple(map, prefix + "NameKeyword", this.NameKeyword);
            this.SetParamArraySimple(map, prefix + "ClusterIdList.", this.ClusterIdList);
            this.SetParamSimple(map, prefix + "IsTagFilter", this.IsTagFilter);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
        }
    }
}

