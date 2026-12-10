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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class ProcessImageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>图片处理的文件输入信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputInfo")]
        public MediaInputInfo InputInfo{ get; set; }

        /// <summary>
        /// <p>图片处理输出文件的目标存储。不填则继承 InputInfo 中的存储位置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }

        /// <summary>
        /// <p>图片处理生成的文件输出的路径。如果不填表示与 InputInfo 中文件所在的目录一致。如果是目录，如<code>/image/201907/</code>，表示继承原文件名输出到该目录。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputDir")]
        public string OutputDir{ get; set; }

        /// <summary>
        /// <p>输出路径，可以为相对路径或者绝对路径。<br>若需定义输出路径，路径需以<code>.{format}</code>结尾。变量名请参考 <a href="https://cloud.tencent.com/document/product/862/37039">文件名变量说明</a>。<br>相对路径示例：</p><li>文件名_{变量名}.{format}</li><li>文件名.{format}</li>绝对路径示例：<li>/自定义路径/文件名_{变量名}.{format}</li>如果不填，则默认为相对路径：{inputName}.{format}。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputPath")]
        public string OutputPath{ get; set; }

        /// <summary>
        /// <p>图片处理模板唯一标识。<br>图片模板功能内测中，如需使用请提交工单申请。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public ulong? Definition{ get; set; }

        /// <summary>
        /// <p>资源ID，需要保证对应资源是开启状态。默认为账号主资源ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>图片处理参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageTask")]
        public ImageTaskInput ImageTask{ get; set; }

        /// <summary>
        /// <p>图片处理编排场景 ID。</p><ul><li>30000：文字水印擦除</li><li>30010：图片扩展</li><li>30100：换装场景</li><li>30030：印花提取</li><li>30040：图片修复</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleId")]
        public ulong? ScheduleId{ get; set; }

        /// <summary>
        /// <p>图片处理附加参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddOnParameter")]
        public AddOnParameter AddOnParameter{ get; set; }

        /// <summary>
        /// <p>任务的事件通知信息，不填代表不获取事件通知。</p><ul><li>当前仅支持 URL 形式回调。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskNotifyConfig")]
        public TaskNotifyConfig TaskNotifyConfig{ get; set; }

        /// <summary>
        /// <p>图片处理拓展参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StdExtInfo")]
        public string StdExtInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "InputInfo.", this.InputInfo);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
            this.SetParamSimple(map, prefix + "OutputDir", this.OutputDir);
            this.SetParamSimple(map, prefix + "OutputPath", this.OutputPath);
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamObj(map, prefix + "ImageTask.", this.ImageTask);
            this.SetParamSimple(map, prefix + "ScheduleId", this.ScheduleId);
            this.SetParamObj(map, prefix + "AddOnParameter.", this.AddOnParameter);
            this.SetParamObj(map, prefix + "TaskNotifyConfig.", this.TaskNotifyConfig);
            this.SetParamSimple(map, prefix + "StdExtInfo", this.StdExtInfo);
        }
    }
}

