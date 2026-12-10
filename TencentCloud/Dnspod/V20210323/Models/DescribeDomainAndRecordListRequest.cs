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

namespace TencentCloud.Dnspod.V20210323.Models
{
    using System.Collections.Generic;

    public class DescribeDomainAndRecordListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>搜索所有域名。AllDomain、GroupIdList、DomainList、DomainIdList 参数传任一个即可。优先级为：AllDomain &gt; GroupIdList  &gt; DomainList &gt; DomainIdList。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllDomain")]
        public string AllDomain{ get; set; }

        /// <summary>
        /// <p>要搜索的域名列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainList")]
        public string[] DomainList{ get; set; }

        /// <summary>
        /// <p>要搜索的域名 ID 列表。</p><p>取值参考：<a href="https://cloud.tencent.com/document/api/1427/56173">DescribeDomain</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainIdList")]
        public ulong?[] DomainIdList{ get; set; }

        /// <summary>
        /// <p>要搜索的域名分组 ID 列表。</p><p>取值参考：<a href="https://cloud.tencent.com/document/api/1427/80523">DescribeDomainGroupList</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupIdList")]
        public ulong?[] GroupIdList{ get; set; }

        /// <summary>
        /// <p>记录类型筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordType")]
        public string RecordType{ get; set; }

        /// <summary>
        /// <p>子域名筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubKeyword")]
        public string SubKeyword{ get; set; }

        /// <summary>
        /// <p>记录值筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValueKeyword")]
        public string ValueKeyword{ get; set; }

        /// <summary>
        /// <p>线路筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// <p>备注筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>记录状态筛选<br>1：正常<br>0：暂停</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public string Enabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AllDomain", this.AllDomain);
            this.SetParamArraySimple(map, prefix + "DomainList.", this.DomainList);
            this.SetParamArraySimple(map, prefix + "DomainIdList.", this.DomainIdList);
            this.SetParamArraySimple(map, prefix + "GroupIdList.", this.GroupIdList);
            this.SetParamSimple(map, prefix + "RecordType", this.RecordType);
            this.SetParamSimple(map, prefix + "SubKeyword", this.SubKeyword);
            this.SetParamSimple(map, prefix + "ValueKeyword", this.ValueKeyword);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
        }
    }
}

