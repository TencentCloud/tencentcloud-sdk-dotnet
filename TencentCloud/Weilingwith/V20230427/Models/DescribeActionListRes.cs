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

namespace TencentCloud.Weilingwith.V20230427.Models
{
    using System.Collections.Generic;

    public class DescribeActionListRes : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 第几页
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPage")]
        public long? TotalPage{ get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalRow")]
        public long? TotalRow{ get; set; }

        /// <summary>
        /// 动作列表查询集合
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionDetailSet")]
        public ActionDetail[] ActionDetailSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "TotalPage", this.TotalPage);
            this.SetParamSimple(map, prefix + "TotalRow", this.TotalRow);
            this.SetParamArrayObj(map, prefix + "ActionDetailSet.", this.ActionDetailSet);
        }
    }
}

