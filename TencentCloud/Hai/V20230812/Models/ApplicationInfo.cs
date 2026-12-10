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

namespace TencentCloud.Hai.V20230812.Models
{
    using System.Collections.Generic;

    public class ApplicationInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationName")]
        public string ApplicationName{ get; set; }

        /// <summary>
        /// 应用描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 应用的环境配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigEnvironment")]
        public string ConfigEnvironment{ get; set; }

        /// <summary>
        /// 系统盘大小下限，单位GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinSystemDiskSize")]
        public long? MinSystemDiskSize{ get; set; }

        /// <summary>
        /// 应用类型，目前该项取值可以为PUBLIC_APPLICATION（公共应用）；PRIVATE_APPLICATION（自定义应用）；COMMUNITY_APPLICATION（社区应用）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationType")]
        public string ApplicationType{ get; set; }

        /// <summary>
        /// 应用状态：CREATING-创建中；ONLINE -正常在线；DELETING -删除中；ARREARS - 欠费隔离
        /// 示例值：ONLINE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationState")]
        public string ApplicationState{ get; set; }

        /// <summary>
        /// 应用创建时间，格式：%Y-%m-%d %H:%M:%S
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 应用大小，单位GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationSize")]
        public long? ApplicationSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "ApplicationName", this.ApplicationName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ConfigEnvironment", this.ConfigEnvironment);
            this.SetParamSimple(map, prefix + "MinSystemDiskSize", this.MinSystemDiskSize);
            this.SetParamSimple(map, prefix + "ApplicationType", this.ApplicationType);
            this.SetParamSimple(map, prefix + "ApplicationState", this.ApplicationState);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ApplicationSize", this.ApplicationSize);
        }
    }
}

