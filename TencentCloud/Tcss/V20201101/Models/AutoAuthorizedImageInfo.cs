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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class AutoAuthorizedImageInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 镜像id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// 镜像名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageName")]
        public string ImageName{ get; set; }

        /// <summary>
        /// 授权时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedTime")]
        public string AuthorizedTime{ get; set; }

        /// <summary>
        /// 授权结果，SUCCESS:成功，REACH_LIMIT:达到授权上限，LICENSE_INSUFFICIENT:授权数不足'
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 是否授权，1：是，0：否
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAuthorized")]
        public ulong? IsAuthorized{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "ImageName", this.ImageName);
            this.SetParamSimple(map, prefix + "AuthorizedTime", this.AuthorizedTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "IsAuthorized", this.IsAuthorized);
        }
    }
}

