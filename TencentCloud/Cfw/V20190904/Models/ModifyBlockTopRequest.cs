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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class ModifyBlockTopRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 操作类型 1 置顶 0取消
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpeType")]
        public string OpeType{ get; set; }

        /// <summary>
        /// 记录id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqueId")]
        public string UniqueId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OpeType", this.OpeType);
            this.SetParamSimple(map, prefix + "UniqueId", this.UniqueId);
        }
    }
}

