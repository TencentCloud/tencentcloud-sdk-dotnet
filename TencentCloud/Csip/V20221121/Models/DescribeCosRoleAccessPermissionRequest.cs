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

    public class DescribeCosRoleAccessPermissionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 关联的appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelAppId")]
        public long? RelAppId{ get; set; }

        /// <summary>
        /// 需要查看的角色id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelRoleId")]
        public string RelRoleId{ get; set; }

        /// <summary>
        /// 桶名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketName")]
        public string BucketName{ get; set; }

        /// <summary>
        /// 过滤器
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public Filter Filter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RelAppId", this.RelAppId);
            this.SetParamSimple(map, prefix + "RelRoleId", this.RelRoleId);
            this.SetParamSimple(map, prefix + "BucketName", this.BucketName);
            this.SetParamObj(map, prefix + "Filter.", this.Filter);
        }
    }
}

