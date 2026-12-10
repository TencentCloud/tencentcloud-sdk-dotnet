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

namespace TencentCloud.Ioa.V20220601.Models
{
    using System.Collections.Generic;

    public class DescribeDeviceDetailListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 系统类型(只支持32位)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsType")]
        public long? OsType{ get; set; }

        /// <summary>
        /// 终端分组id(只支持32位)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public long? GroupId{ get; set; }

        /// <summary>
        /// 过滤条件、分页参数
        /// <li>Name - String - 过滤支持：是 - 操作符:eq,like - 排序支持：是 。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Condition")]
        public Condition Condition{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OsType", this.OsType);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamObj(map, prefix + "Condition.", this.Condition);
        }
    }
}

