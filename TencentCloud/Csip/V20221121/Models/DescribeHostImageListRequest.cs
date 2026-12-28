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

    public class DescribeHostImageListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>集群 CA 证书 MD5（32 位十六进制）。为空表示查全量镜像（不富化风险信息）；不为空时按集群过滤并富化扫描状态+漏洞/木马/敏感信息计数+扫描时间。入参限制：长度必须等于 32 个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCaMD5")]
        public string ClusterCaMD5{ get; set; }

        /// <summary>
        /// <p>通用 ListFilter 结构（含 Filters 数组 + ListFindOption 分页）。支持的过滤字段：Host / ImageId / ImageName / HasRunningContainer。排序字段：CreateTime / ContainerCount / HostCount / ImageName，默认 id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public Filter Filter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "ClusterCaMD5", this.ClusterCaMD5);
            this.SetParamObj(map, prefix + "Filter.", this.Filter);
        }
    }
}

