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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class RumProject : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 项目名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 创建者 id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// 实例 id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 项目仓库地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Repo")]
        public string Repo{ get; set; }

        /// <summary>
        /// 项目网址地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URL")]
        public string URL{ get; set; }

        /// <summary>
        /// 项目采样频率
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rate")]
        public string Rate{ get; set; }

        /// <summary>
        /// 项目唯一key（长度 12 位）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// 是否开启url聚类
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableURLGroup")]
        public long? EnableURLGroup{ get; set; }

        /// <summary>
        /// 实例名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// 项目 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// 实例 key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceKey")]
        public string InstanceKey{ get; set; }

        /// <summary>
        /// 项目描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }

        /// <summary>
        /// 是否星标  1:是 0:否
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsStar")]
        public long? IsStar{ get; set; }

        /// <summary>
        /// 项目状态(1 创建中，2 运行中，3 异常，4 重启中，5 停止中，6 已停止， 7 销毁中，8 已销毁)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectStatus")]
        public long? ProjectStatus{ get; set; }

        /// <summary>
        /// 日志接入点，用户忽略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessPoint")]
        public string AccessPoint{ get; set; }

        /// <summary>
        /// kafka旁路配置信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kafka")]
        public Kafka Kafka{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Repo", this.Repo);
            this.SetParamSimple(map, prefix + "URL", this.URL);
            this.SetParamSimple(map, prefix + "Rate", this.Rate);
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "EnableURLGroup", this.EnableURLGroup);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "InstanceKey", this.InstanceKey);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
            this.SetParamSimple(map, prefix + "IsStar", this.IsStar);
            this.SetParamSimple(map, prefix + "ProjectStatus", this.ProjectStatus);
            this.SetParamSimple(map, prefix + "AccessPoint", this.AccessPoint);
            this.SetParamObj(map, prefix + "Kafka.", this.Kafka);
        }
    }
}

