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

namespace TencentCloud.Vcube.V20220410.Models
{
    using System.Collections.Generic;

    public class CreateXMagicRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用ApplicationId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public ulong? ApplicationId{ get; set; }

        /// <summary>
        /// 营业执照
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyPermit")]
        public string CompanyPermit{ get; set; }

        /// <summary>
        /// 公司类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyType")]
        public string CompanyType{ get; set; }

        /// <summary>
        /// 公司名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompanyName")]
        public string CompanyName{ get; set; }

        /// <summary>
        /// 优图资源id列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XMagicResourceIds")]
        public string[] XMagicResourceIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "CompanyPermit", this.CompanyPermit);
            this.SetParamSimple(map, prefix + "CompanyType", this.CompanyType);
            this.SetParamSimple(map, prefix + "CompanyName", this.CompanyName);
            this.SetParamArraySimple(map, prefix + "XMagicResourceIds.", this.XMagicResourceIds);
        }
    }
}

