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

namespace TencentCloud.Rce.V20201103.Models
{
    using System.Collections.Generic;

    public class InputModifyNameFront : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 名单ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameListId")]
        public long? NameListId{ get; set; }

        /// <summary>
        /// 名单名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListName")]
        public string ListName{ get; set; }

        /// <summary>
        /// 名单状态 [1 启用 2 停用]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NameListId", this.NameListId);
            this.SetParamSimple(map, prefix + "ListName", this.ListName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
        }
    }
}

