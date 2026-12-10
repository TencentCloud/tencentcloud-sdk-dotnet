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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class CreateOrUpdateConfigFileAndReleaseRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 配置文件列表详情	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigFilePublishInfo")]
        public ConfigFilePublishInfo ConfigFilePublishInfo{ get; set; }

        /// <summary>
        /// 控制开启校验配置版本是否已经存在
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrictEnable")]
        public bool? StrictEnable{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamObj(map, prefix + "ConfigFilePublishInfo.", this.ConfigFilePublishInfo);
            this.SetParamSimple(map, prefix + "StrictEnable", this.StrictEnable);
        }
    }
}

