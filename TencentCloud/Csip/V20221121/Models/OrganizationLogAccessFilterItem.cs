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

    public class OrganizationLogAccessFilterItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>过滤字段。多个过滤条件之间为 AND。Common 在 Uin、NickName、MemberId 之间为 OR</p>
        /// 枚举值：
        /// Common：同时搜索 Uin、NickName、MemberId
        /// Uin：主账号 UIN
        /// NickName：账号昵称
        /// MemberId：成员 ID
        /// AppId：AppId
        /// NodeName：部门名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>过滤值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Values")]
        public string[] Values{ get; set; }

        /// <summary>
        /// <p>比较方式</p>
        /// 枚举值：
        /// 1：等于
        /// 6：不等于
        /// 7：在列表中
        /// 8：不在列表中
        /// 9：模糊匹配
        /// 13：非模糊匹配
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperatorType")]
        public long? OperatorType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "Values.", this.Values);
            this.SetParamSimple(map, prefix + "OperatorType", this.OperatorType);
        }
    }
}

