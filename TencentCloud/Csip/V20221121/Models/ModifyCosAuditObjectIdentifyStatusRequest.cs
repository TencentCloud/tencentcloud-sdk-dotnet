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

    public class ModifyCosAuditObjectIdentifyStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>文本识别状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextIdentifyStatus")]
        public long? TextIdentifyStatus{ get; set; }

        /// <summary>
        /// <p>图片识别状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageIdentifyStatus")]
        public long? ImageIdentifyStatus{ get; set; }

        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "TextIdentifyStatus", this.TextIdentifyStatus);
            this.SetParamSimple(map, prefix + "ImageIdentifyStatus", this.ImageIdentifyStatus);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
        }
    }
}

