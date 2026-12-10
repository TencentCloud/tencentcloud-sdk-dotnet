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

namespace TencentCloud.Gs.V20191118.Models
{
    using System.Collections.Generic;

    public class AndroidInstanceImage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 镜像 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceImageId")]
        public string AndroidInstanceImageId{ get; set; }

        /// <summary>
        /// 镜像名称，由业务方自定义，仅用于展示
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceImageName")]
        public string AndroidInstanceImageName{ get; set; }

        /// <summary>
        /// 镜像状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceImageState")]
        public string AndroidInstanceImageState{ get; set; }

        /// <summary>
        /// 镜像可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceImageZone")]
        public string AndroidInstanceImageZone{ get; set; }

        /// <summary>
        /// 镜像描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceImageDescription")]
        public string AndroidInstanceImageDescription{ get; set; }

        /// <summary>
        /// 安卓10
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidVersion")]
        public string AndroidVersion{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 镜像型号。
        /// YS1：基础型云手机
        /// GC0、GC1、GC2：三种性能型云手机
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceImageModel")]
        public string AndroidInstanceImageModel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AndroidInstanceImageId", this.AndroidInstanceImageId);
            this.SetParamSimple(map, prefix + "AndroidInstanceImageName", this.AndroidInstanceImageName);
            this.SetParamSimple(map, prefix + "AndroidInstanceImageState", this.AndroidInstanceImageState);
            this.SetParamSimple(map, prefix + "AndroidInstanceImageZone", this.AndroidInstanceImageZone);
            this.SetParamSimple(map, prefix + "AndroidInstanceImageDescription", this.AndroidInstanceImageDescription);
            this.SetParamSimple(map, prefix + "AndroidVersion", this.AndroidVersion);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "AndroidInstanceImageModel", this.AndroidInstanceImageModel);
        }
    }
}

