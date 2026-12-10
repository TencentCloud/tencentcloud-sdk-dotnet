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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class UpdateServerlessSpaceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Serveless索引空间ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceId")]
        public string SpaceId{ get; set; }

        /// <summary>
        /// Serveless索引空间名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceName")]
        public string SpaceName{ get; set; }

        /// <summary>
        /// kibana内网开关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaPrivateAccess")]
        public string KibanaPrivateAccess{ get; set; }

        /// <summary>
        /// kibana公网开关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaPublicAccess")]
        public string KibanaPublicAccess{ get; set; }

        /// <summary>
        /// kibana公网白名单
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KibanaPublicAcl")]
        public EsAcl KibanaPublicAcl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SpaceId", this.SpaceId);
            this.SetParamSimple(map, prefix + "SpaceName", this.SpaceName);
            this.SetParamSimple(map, prefix + "KibanaPrivateAccess", this.KibanaPrivateAccess);
            this.SetParamSimple(map, prefix + "KibanaPublicAccess", this.KibanaPublicAccess);
            this.SetParamObj(map, prefix + "KibanaPublicAcl.", this.KibanaPublicAcl);
        }
    }
}

