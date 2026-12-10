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

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class ListDSPACosMetaResourcesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DspaId")]
        public string DspaId{ get; set; }

        /// <summary>
        /// 过滤数组。支持的Name：
        /// Bucket - 桶名，支持模糊匹配
        /// 
        /// ResoureRegion - 资源所处地域，需要填写完整地域名称，不支持模糊匹配。
        /// 
        /// Valid -- 资源是否有效，"1" 表示有效，"0"表示无效。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public DspaDataSourceMngFilter[] Filters{ get; set; }

        /// <summary>
        /// 偏移量，默认为0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 返回数量，默认为100。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 资源绑定状态过滤，默认为全部
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindType")]
        public string BindType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DspaId", this.DspaId);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "BindType", this.BindType);
        }
    }
}

