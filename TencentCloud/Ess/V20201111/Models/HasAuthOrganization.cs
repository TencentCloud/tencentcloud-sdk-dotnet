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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class HasAuthOrganization : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>授权企业id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationId")]
        public string OrganizationId{ get; set; }

        /// <summary>
        /// <p>授权企业名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationName")]
        public string OrganizationName{ get; set; }

        /// <summary>
        /// <p>被授权企业id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedOrganizationId")]
        public string AuthorizedOrganizationId{ get; set; }

        /// <summary>
        /// <p>被授权企业名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedOrganizationName")]
        public string AuthorizedOrganizationName{ get; set; }

        /// <summary>
        /// <p>授权模板id（仅当授权方式为模板授权时有值）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public string TemplateId{ get; set; }

        /// <summary>
        /// <p>授权模板名称（仅当授权方式为模板授权时有值）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>授权时间，格式为时间戳，单位s</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizeTime")]
        public long? AuthorizeTime{ get; set; }

        /// <summary>
        /// <p>授权印章id（仅当授权方式为印章授权时有值）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealIds")]
        public string[] SealIds{ get; set; }

        /// <summary>
        /// <p>授权印章类型（仅当授权方式为印章类型授权时有值）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealTypes")]
        public string[] SealTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OrganizationId", this.OrganizationId);
            this.SetParamSimple(map, prefix + "OrganizationName", this.OrganizationName);
            this.SetParamSimple(map, prefix + "AuthorizedOrganizationId", this.AuthorizedOrganizationId);
            this.SetParamSimple(map, prefix + "AuthorizedOrganizationName", this.AuthorizedOrganizationName);
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "AuthorizeTime", this.AuthorizeTime);
            this.SetParamArraySimple(map, prefix + "SealIds.", this.SealIds);
            this.SetParamArraySimple(map, prefix + "SealTypes.", this.SealTypes);
        }
    }
}

