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

namespace TencentCloud.Wav.V20210129.Models
{
    using System.Collections.Generic;

    public class ExternalContactSimpleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 外部联系人的userId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalUserId")]
        public string ExternalUserId{ get; set; }

        /// <summary>
        /// 添加了此外部联系人的企业成员userId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// 添加了此外部联系人的企业成员的姓名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SalesName")]
        public string SalesName{ get; set; }

        /// <summary>
        /// 添加了此外部联系人的企业成员的归属部门id列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DepartmentIdList")]
        public long?[] DepartmentIdList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ExternalUserId", this.ExternalUserId);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "SalesName", this.SalesName);
            this.SetParamArraySimple(map, prefix + "DepartmentIdList.", this.DepartmentIdList);
        }
    }
}

